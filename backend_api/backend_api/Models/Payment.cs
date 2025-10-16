using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_api.Models
{

    public enum PaymentStatus
    {
        Created ,
        Succeeded,
        Refunded,
        Failed
    }

    public class Payment
    {
        [Key]
        public int Id { get; set; }

        // FK to Booking
        public int? BookingId { get; set; }
        public Booking? Booking { get; set; }  // Navigation

        [Required]
        public long AmountCents { get; set; }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = "INR";

        [MaxLength(200)]
        public string StripePaymentIntentId { get; set; }

        [Required]
        public PaymentStatus Status { get; set; } = PaymentStatus.Created;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

}
