using System.ComponentModel.DataAnnotations;

namespace backend_api.DTOs
{
    public class UpdateBookingDto
    {
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }

        [Required]
        public DateTime AppointmentDateTime { get; set; }
    }

    public class UpdateBookingResponse
    {
        public int Id { get; set; }
        public string PatientUserId { get; set; }
        public string Reason { get; set; }

        public DateTime AppointmentDateTime { get; set; }
    }
}
