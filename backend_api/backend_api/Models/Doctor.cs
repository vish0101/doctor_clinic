using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_api.Models
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }

        // Link to ApplicationUser
        [Required]
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        // Doctor specialty (e.g., "Cardiologist")
        [MaxLength(100)]
        public string Specialty { get; set; }

        // About / Bio
        [MaxLength(500)]
        public string About { get; set; }

        // Clinic settings (1-to-1)
        public DoctorSetting Setting { get; set; }

        // Doctor profile created date
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
