using backend_api.Models;

namespace backend_api.DTOs
{
    public class PaymentResponseDTO
    {
        public int Id { get; set; }
        public int? BookingId { get; set; }
        public long AmountCents { get; set; }
        public string Currency { get; set; }
        public string ClientSecret { get; set; } = string.Empty;
        public string PaymentIntentId { get; set; } = string.Empty;
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
