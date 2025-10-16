using System.ComponentModel.DataAnnotations;

namespace backend_api.Models
{
    public class DoctorSetting
    {
        [Key]
        public int Id { get; set; }

        public int DoctorId { get; set; } // Optional link to doctor user
        public Doctor Doctor { get; set; }

        [Required]
        public TimeSpan ClinicStartTime { get; set; }     // Using constructor: TimeSpan(days, hours, minutes, seconds)
                                                          //TimeSpan duration1 = new TimeSpan(0, 9, 0, 0); // 9 hours

        [Required]
        public TimeSpan ClinicEndTime { get; set; }

        [Required]
        public int SlotDurationMinutes { get; set; } = 60;

        [Required]
        public int AdvanceBookingDays { get; set; } = 60; // Max 2 months in future

       

        // List of vacation/off days
        public ICollection<DoctorVacation> Vacations { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
