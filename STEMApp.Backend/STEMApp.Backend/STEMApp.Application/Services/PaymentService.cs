using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using STEMApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace STEMApp.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private const string DefaultCurrency = "INR";

        private readonly IUnitOfWork _uow;
        private readonly IPaymentGateway _gateway;

        public PaymentService(IUnitOfWork uow, IPaymentGateway gateway)
        {
            _uow = uow;
            _gateway = gateway;
        }

        // ---------- Step 1: checkout ----------

        public async Task<CheckoutResponseDto> CreateCheckoutAsync(Guid studentId, Guid courseId)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId);
            if (course == null || !course.IsActive)
                throw new KeyNotFoundException("Course not found.");

            if (course.IsFree)
                throw new InvalidOperationException("This course is free and does not need payment.");

            if (course.Price <= 0)
                throw new InvalidOperationException("This course has no price set.");
            if (course == null || !course.IsPublished)
                throw new KeyNotFoundException("Course not found.");

            if (course.Price <= 0)
                throw new InvalidOperationException("This course is free and does not need payment.");

            var alreadyOwned = await _uow.Enrollments.FindAsync(item =>
                item.StudentId == studentId && item.CourseId == courseId);
            if (alreadyOwned.Any())
                throw new InvalidOperationException("You already own this course.");

            // The price always comes from the database, never from the client.
            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                StudentId = studentId,
                CourseId = courseId,
                Amount = course.Price,
                Currency = DefaultCurrency,
                Status = PaymentStatus.Pending,
                Provider = _gateway.Provider,
                CreatedAt = DateTime.UtcNow
            };

            var amountInSmallestUnit = (long)Math.Round(course.Price * 100m, MidpointRounding.AwayFromZero);
            var order = await _gateway.CreateOrderAsync(amountInSmallestUnit, payment.Currency, payment.Id.ToString("N"));

            payment.GatewayOrderId = order.OrderId;
            await _uow.Payments.AddAsync(payment);
            await _uow.SaveChangesAsync();

            return new CheckoutResponseDto
            {
                PaymentId = payment.Id,
                OrderId = payment.GatewayOrderId,
                Amount = payment.Amount,
                AmountInSmallestUnit = amountInSmallestUnit,
                Currency = payment.Currency,
                CourseId = course.Id,
                CourseTitle = course.Title,
                Provider = _gateway.Provider,
                PublicKey = _gateway.PublicKey
            };
        }

        // ---------- Step 2: verify from the frontend ----------

        public async Task<PaymentStatusDto> VerifyPaymentAsync(Guid studentId, VerifyPaymentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.OrderId) ||
                string.IsNullOrWhiteSpace(request.PaymentId) ||
                string.IsNullOrWhiteSpace(request.Signature))
                throw new ArgumentException("OrderId, PaymentId and Signature are required.");

            var payment = await FindPaymentByOrderAsync(request.OrderId);
            if (payment == null || payment.StudentId != studentId)
                throw new KeyNotFoundException("Payment not found.");

            if (!_gateway.VerifyPaymentSignature(request.OrderId, request.PaymentId, request.Signature))
                throw new InvalidOperationException("Payment verification failed.");

            await MarkPaidAsync(payment, request.PaymentId);
            return ToStatusDto(payment);
        }

        // ---------- Step 3: gateway webhook (backup) ----------

        public async Task HandleWebhookAsync(string rawBody, string? signature)
        {
            if (string.IsNullOrWhiteSpace(signature) || !_gateway.VerifyWebhookSignature(rawBody, signature))
                throw new UnauthorizedAccessException("Invalid webhook signature.");

            using var doc = JsonDocument.Parse(rawBody);
            var root = doc.RootElement;

            var eventName = root.TryGetProperty("event", out var ev) ? ev.GetString() : null;
            if (eventName != "payment.captured" && eventName != "payment.failed")
                return; // events we do not care about

            var entity = root.GetProperty("payload").GetProperty("payment").GetProperty("entity");
            var orderId = entity.GetProperty("order_id").GetString();
            var gatewayPaymentId = entity.GetProperty("id").GetString();
            if (string.IsNullOrWhiteSpace(orderId) || string.IsNullOrWhiteSpace(gatewayPaymentId))
                return;

            var payment = await FindPaymentByOrderAsync(orderId);
            if (payment == null)
                return; // unknown order: acknowledge so the gateway stops retrying

            if (eventName == "payment.captured")
            {
                await MarkPaidAsync(payment, gatewayPaymentId);
            }
            else if (payment.Status == PaymentStatus.Pending)
            {
                payment.Status = PaymentStatus.Failed;
                payment.GatewayPaymentId = gatewayPaymentId;
                await _uow.SaveChangesAsync();
            }
        }

        // ---------- Reads ----------

        public async Task<PaymentStatusDto> GetStatusAsync(Guid studentId, string orderId)
        {
            var payment = await FindPaymentByOrderAsync(orderId);
            if (payment == null || payment.StudentId != studentId)
                throw new KeyNotFoundException("Payment not found.");

            return ToStatusDto(payment);
        }

        public async Task<IReadOnlyList<PurchasedCourseDto>> GetMyCoursesAsync(Guid studentId)
        {
            var enrollments = (await _uow.Enrollments.FindAsync(item => item.StudentId == studentId)).ToList();
            if (enrollments.Count == 0)
                return Array.Empty<PurchasedCourseDto>();

            var courseIds = enrollments.Select(item => item.CourseId).ToList();
            var courses = (await _uow.Courses.FindAsync(course => courseIds.Contains(course.Id)))
                .ToDictionary(course => course.Id);

            return enrollments
                .Where(item => courses.ContainsKey(item.CourseId))
                .OrderByDescending(item => item.EnrolledAt)
                .Select(item => new PurchasedCourseDto
                {
                    CourseId = item.CourseId,
                    Title = courses[item.CourseId].Title,
                    EnrolledAt = item.EnrolledAt
                })
                .ToList();
        }

        // ---------- Helpers ----------

        private async Task<Payment?> FindPaymentByOrderAsync(string orderId)
        {
            var matches = await _uow.Payments.FindAsync(item => item.GatewayOrderId == orderId);
            return matches.FirstOrDefault();
        }

        /// <summary>
        /// Idempotent: called by both /verify and the webhook, in either order, any number of times.
        /// A unique index on Enrollment (StudentId, CourseId) is the final guard against duplicates.
        /// </summary>
        private async Task MarkPaidAsync(Payment payment, string gatewayPaymentId)
        {
            if (payment.Status == PaymentStatus.Paid)
                return;

            payment.Status = PaymentStatus.Paid;
            payment.GatewayPaymentId = gatewayPaymentId;
            payment.PaidAt = DateTime.UtcNow;

            var existing = await _uow.Enrollments.FindAsync(item =>
                item.StudentId == payment.StudentId && item.CourseId == payment.CourseId);

            if (!existing.Any())
            {
                await _uow.Enrollments.AddAsync(new Enrollment
                {
                    Id = Guid.NewGuid(),
                    StudentId = payment.StudentId,
                    CourseId = payment.CourseId,
                    PaymentId = payment.Id,
                    EnrolledAt = DateTime.UtcNow
                });
            }

            // If your repositories return untracked entities, call _uow.Payments.Update(payment) before this.
            await _uow.SaveChangesAsync();
        }

        private static PaymentStatusDto ToStatusDto(Payment payment) => new()
        {
            OrderId = payment.GatewayOrderId,
            CourseId = payment.CourseId,
            Status = payment.Status.ToString(),
            PaidAt = payment.PaidAt
        };
    }
}