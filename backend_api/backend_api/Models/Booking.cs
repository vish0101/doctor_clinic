using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
 
namespace backend_api.Models
{
    public enum BookingStatus
    {
        Pending = 0,
        Confirmed = 1,
        Rejected = 2,
        Cancelled = 3,
        Completed = 4
    }
    public class Booking
    {
        [Key]
        public int Id { get; set; }


        [Required]
        public string PatientUserId { get; set; }
        [ForeignKey("PatientUserId")]
        public ApplicationUser Patient { get; set; }


        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }


        [Required]
        public DateTime AppointmentDateTime { get; set; } // Single datetime for the appointment
        //All 1-hour slot calculations can be done in your business logic(AppointmentDateTime + 1 hour)
        //Collision checks still work by comparing AppointmentDateTime with existing bookings.


        [Required]
        public BookingStatus Status { get; set; } = BookingStatus.Pending;




        //public int? PaymentId { get; set; }
        public Payment Payment { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

    }
}


//public string ApprovedByUserId { get; set; }
//[ForeignKey("ApprovedByUserId")]
//public ApplicationUser ApprovedBy { get; set; }


//public int? RevisitBookingId { get; set; }
//[ForeignKey("RevisitBookingId")]
//public Booking RevisitBooking { get; set; }
