using backend_api.Models;

namespace backend_api.DTOs
{

    public class PatientDTO
    {
        public int Id { get; set; }

        // From ApplicationUser
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }       // IdentityUser property
        public string PhoneNumber { get; set; }
        public string ProfilePictureUrl { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime DateOfBirth { get; set; }

        // From Patient
        public Gender Gender { get; set; }
        public string IllnessHistory { get; set; }
    }


}
