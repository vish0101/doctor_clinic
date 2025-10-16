using backend_api.Models;
using System.ComponentModel.DataAnnotations;

namespace backend_api.DTOs
{
    public class RegisterDTO
    {
       
        // Basic identity fields
        // Personal info
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot be longer than 50 characters")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        // Contact info
        [Required(ErrorMessage = "Country code is required")]
        [RegularExpression(@"^\+\d{1,3}$", ErrorMessage = "Invalid country code format (e.g. +91)")]
        public string CountryCode { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(10, ErrorMessage = "Phone number must be 10 digits")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; }

        // Authentication info
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 20 characters")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[!@#$&*]).{8,}$",
            ErrorMessage = "Password must have at least one uppercase letter and one special character")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match")]
        public string ConfirmPassword { get; set; }

        // Patient-specific info
        [StringLength(500, ErrorMessage = "Illness history cannot be longer than 500 characters")]
        public string IllnessHistory { get; set; }

        // ✅ New: Profile picture upload
        public IFormFile? ProfilePicture { get; set; }
    }
}
