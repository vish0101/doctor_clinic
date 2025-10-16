namespace backend_api.DTOs
{
    public class BookingListDTO
    {
        public int Id { get; set; }
        public string PatientUserId { get; set; }
        public string PatientName { get; set; }
        public string Reason { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public string Status { get; set; }

        // Payment info
        public long? PaymentAmount { get; set; }
        public string PaymentCurrency { get; set; }
        public string PaymentStatus { get; set; }
    }
}
