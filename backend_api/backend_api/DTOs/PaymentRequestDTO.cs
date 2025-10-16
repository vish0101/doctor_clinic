using System.ComponentModel.DataAnnotations;

namespace backend_api.DTOs
{
    public class PaymentRequestDTO
    {

        [Required]
        public long AmountCents { get; set; }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = "INR";
    }
}
