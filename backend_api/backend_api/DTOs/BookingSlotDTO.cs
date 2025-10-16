namespace backend_api.DTOs
{
    public class BookingSlotDTO
    {
        public DateTime Time { get; set; }
        public bool Available { get; set; }
    }

    public class ClinicVacationDTO
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
    }

    public class BookingAvailabilityResponseDTO
    {
        public List<BookingSlotDTO> AvailableSlots { get; set; } = new();
        public List<ClinicVacationDTO> Vacations { get; set; } = new();
    }
}
