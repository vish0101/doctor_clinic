namespace backend_api.DTOs
{
    public class CheckDoctorSettingConflictDTO
    {
        public TimeSpan? ClinicStartTime { get; set; }
        public TimeSpan? ClinicEndTime { get; set; }
        public int? AdvanceBookingDays { get; set; }
        public DateTime? VacationStart { get; set; }
        public DateTime? VacationEnd { get; set; }
    }
}
