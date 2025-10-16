using System.ComponentModel.DataAnnotations;

namespace backend_api.DTOs
{
    public class UpdateDoctorSettingDTO
    {
        [Required]
        public TimeSpan ClinicStartTime { get; set; }

        [Required]
        public TimeSpan ClinicEndTime { get; set; }

        [Range(10, 240, ErrorMessage = "Slot duration must be between 10 and 240 minutes.")]
        public int SlotDurationMinutes { get; set; }

        [Range(1, 180, ErrorMessage = "Advance booking days must be between 1 and 180.")]
        public int AdvanceBookingDays { get; set; }

        // Optional vacation days (list of dates/periods)
        //public ICollection<DoctorVacationDTO>? Vacations { get; set; }
    }
}
