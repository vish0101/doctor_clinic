using System.ComponentModel.DataAnnotations;

namespace backend_api.Models
{
    public class DoctorVacation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DoctorSettingId { get; set; } // FK to DoctorSetting
        public DoctorSetting DoctorSetting { get; set; }    // Add this navigation property

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Reason { get; set; } // Optional, e.g., "Conference", "Sick leave"
    }
}
