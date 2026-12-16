using System;

namespace STEMApp.Application.DTOs
{
    /// <summary>Returned by checkout. The frontend passes these to the gateway popup.</summary>
    public class CheckoutResponseDto
    {
        public Guid PaymentId { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public long AmountInSmallestUnit { get; set; }
        public string Currency { get; set; } = "INR";
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;
        public string PublicKey { get; set; } = string.Empty;
    }

    /// <summary>What the gateway popup returns on success; the frontend forwards it unchanged.</summary>
    public class VerifyPaymentRequest
    {
        public string OrderId { get; set; } = string.Empty;
        public string PaymentId { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }

    public class PaymentStatusDto
    {
        public string OrderId { get; set; } = string.Empty;
        public Guid CourseId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
    }

    public class PurchasedCourseDto
    {
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
    }
}