using backend_api.Models;

namespace backend_api.DTOs
{
    public class PatientProfileUpdateDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }       // IdentityUser property
        public string PhoneNumber { get; set; }
        public string CountryCode { get; set; }
        //public string ProfilePictureUrl { get; set; }
        public DateTime DateOfBirth { get; set; }

        // From Patient
        public Gender Gender { get; set; }
        public string IllnessHistory { get; set; }
    }
}
