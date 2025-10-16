namespace backend_api.DTOs
{
    public class DoctorSettingResponseDTO
    {
        public TimeSpan ClinicStartTime { get; set; }
        public TimeSpan ClinicEndTime { get; set; }
        public int SlotDurationMinutes { get; set; }
        public int AdvanceBookingDays { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<DoctorVacationDTO> Vacations { get; set; } = new();
    }
}
