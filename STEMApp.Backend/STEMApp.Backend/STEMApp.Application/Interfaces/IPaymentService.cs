using STEMApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace STEMApp.Application.Interfaces
{
    public interface IPaymentService
    {
        /// <summary>Creates a Pending payment and a gateway order. Price is read from the database.</summary>
        Task<CheckoutResponseDto> CreateCheckoutAsync(Guid studentId, Guid courseId);

        /// <summary>Verifies the gateway signature, marks the payment Paid and enrolls the student.</summary>
        Task<PaymentStatusDto> VerifyPaymentAsync(Guid studentId, VerifyPaymentRequest request);

        /// <summary>Handles the gateway callback. Throws UnauthorizedAccessException on a bad signature.</summary>
        Task HandleWebhookAsync(string rawBody, string? signature);

        Task<PaymentStatusDto> GetStatusAsync(Guid studentId, string orderId);

        Task<IReadOnlyList<PurchasedCourseDto>> GetMyCoursesAsync(Guid studentId);
    }
}