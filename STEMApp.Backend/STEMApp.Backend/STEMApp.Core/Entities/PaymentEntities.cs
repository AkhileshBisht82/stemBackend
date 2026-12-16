using STEMApp.Core.Enums;
using System;

namespace STEMApp.Core.Entities
{
    public class Payment: BaseEntity
    {
        
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }

        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        /// <summary>"Razorpay" or "Fake".</summary>
        public string Provider { get; set; } = string.Empty;
        public string GatewayOrderId { get; set; } = string.Empty;
        public string? GatewayPaymentId { get; set; }

       
        public DateTime? PaidAt { get; set; }

    }

    public class Enrollment :BaseEntity
    {
    
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public Guid? PaymentId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        
    }

    // ASSUMED: your existing Course entity needs at least these members.
    // public class Course { public Guid Id; public string Title; public decimal Price; public bool IsPublished; }
}

namespace STEMApp.Core.Enums
{
    public enum PaymentStatus
    {
        Pending = 0,
        Paid = 1,
        Failed = 2,
        Refunded = 3
    }
}