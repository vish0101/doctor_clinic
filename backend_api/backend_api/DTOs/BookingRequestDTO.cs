using System.ComponentModel.DataAnnotations;

namespace backend_api.DTOs
{
    public class BookingRequestDTO
    {
        [Required]
        public string PatientUserId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }

        [Required]
        public DateTime AppointmentDateTime { get; set; }

        [Required]
        public string PaymentIntentId { get; set; } // 👈 new
    }
}
