using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Application.Services;
using STEMApp.Core.Enums;
using System.Security.Claims;

namespace STEMApp.API.Controllers
{
    /// <summary>
    /// Course purchase flow: checkout -> pay at gateway -> verify -> enrolled.
    /// The student id always comes from the JWT, never from the request.
    /// </summary>
    [ApiController]
    [Route("api")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IPaymentGateway _gateway;

        public PaymentsController(IPaymentService paymentService, IPaymentGateway gateway)
        {
            _paymentService = paymentService;
            _gateway = gateway;
        }

        private Guid GetUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }

        /// <summary>Step 1: create a payment order for a course.</summary>
        [HttpPost("courses/{courseId:guid}/checkout")]
        [Authorize(Roles = nameof(UserRole.Student))]
        [ProducesResponseType(typeof(CheckoutResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Checkout(Guid courseId)
        {
            try
            {
                return Ok(await _paymentService.CreateCheckoutAsync(GetUserId(), courseId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Step 2: after the gateway popup succeeds, the frontend sends the result here.</summary>
        [HttpPost("payments/verify")]
        [Authorize(Roles = nameof(UserRole.Student))]
        [ProducesResponseType(typeof(PaymentStatusDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Verify([FromBody] VerifyPaymentRequest request)
        {
            try
            {
                return Ok(await _paymentService.VerifyPaymentAsync(GetUserId(), request));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Gateway -> server callback. No JWT here; security is the signature check.
        /// Always answers 200 for valid signatures so the gateway does not retry forever.
        /// </summary>
        [HttpPost("payments/webhook")]
        [AllowAnonymous]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Webhook()
        {
            // The signature is computed over the exact raw body, so read it untouched.
            using var reader = new StreamReader(Request.Body);
            var rawBody = await reader.ReadToEndAsync();
            var signature = Request.Headers["X-Razorpay-Signature"].ToString();

            try
            {
                await _paymentService.HandleWebhookAsync(rawBody, signature);
                return Ok();
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        /// <summary>Poll this while showing "payment processing".</summary>
        [HttpGet("payments/{orderId}/status")]
        [Authorize(Roles = nameof(UserRole.Student))]
        [ProducesResponseType(typeof(PaymentStatusDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetStatus(string orderId)
        {
            try
            {
                return Ok(await _paymentService.GetStatusAsync(GetUserId(), orderId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>Courses the student has purchased.</summary>
        [HttpGet("students/me/courses")]
        [Authorize(Roles = nameof(UserRole.Student))]
        [ProducesResponseType(typeof(IReadOnlyList<PurchasedCourseDto>), 200)]
        public async Task<IActionResult> GetMyCourses()
        {
            return Ok(await _paymentService.GetMyCoursesAsync(GetUserId()));
        }

        /// <summary>
        /// TEST ONLY. Works only when Payments:Provider = "Fake". Returns a valid paymentId + signature
        /// for an order so you can call /payments/verify from Swagger without a real gateway.
        /// With the Razorpay provider this endpoint returns 404.
        /// </summary>
        [HttpPost("payments/dev/simulate/{orderId}")]
        [Authorize(Roles = nameof(UserRole.Student))]
        [ProducesResponseType(typeof(VerifyPaymentRequest), 200)]
        [ProducesResponseType(404)]
        public IActionResult SimulatePayment(string orderId)
        {
            if (_gateway is not FakePaymentGateway fake)
                return NotFound();

            var paymentId = "pay_fake_" + Guid.NewGuid().ToString("N");
            return Ok(new VerifyPaymentRequest
            {
                OrderId = orderId,
                PaymentId = paymentId,
                Signature = fake.Sign(orderId, paymentId)
            });
        }
    }
}