using backend_api.Models;

namespace backend_api.DTOs
{
    public class BookingResponseDTO
    {
        public int Id { get; set; }
        public string PatientUserId { get; set; }
        public string PatientName { get; set; } // from ApplicationUser
        public string Reason { get; set; }
        //public bool isBlocked { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public string profileUrl;
        public BookingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public PaymentResponseDTO? Payment { get; set; }

    }
}
