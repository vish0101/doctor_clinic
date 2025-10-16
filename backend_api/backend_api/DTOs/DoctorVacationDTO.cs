using System.ComponentModel.DataAnnotations;

namespace backend_api.DTOs
{
    public class DoctorVacationDTO
    {
        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
    }
}
