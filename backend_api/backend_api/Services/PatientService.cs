using backend_api.DTOs;
using backend_api.ExceptionHandler;
using backend_api.Models;
using backend_api.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend_api.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository; 
        private readonly UserManager<ApplicationUser> _userManager;

        public PatientService(IPatientRepository patientRepository, UserManager<ApplicationUser> userManager)
        {
            _patientRepository = patientRepository;
            _userManager = userManager;
        }

        public async Task<bool> UpdatePatientProfile(string userId, PatientProfileUpdateDTO profile)
        {
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));

            // ✅ Fetch Patient including User (tracked)
            var patient = await _patientRepository.GetAll()
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (patient == null || patient.User == null)
                return false;

            var user = patient.User; // use tracked User instance

            // ✅ Update IdentityUser fields
            user.UserName = profile.Email;
            user.Email = profile.Email;
            user.FirstName = profile.FirstName;
            user.LastName = profile.LastName;
            user.DateOfBirth = profile.DateOfBirth;
            user.CountryCode = profile.CountryCode;
            user.PhoneNumber = profile.PhoneNumber;

            // ✅ Update Patient-specific fields
            patient.Gender = profile.Gender;
            patient.IllnessHistory = profile.IllnessHistory;

            // ✅ Save changes via Patient repository (user is tracked via navigation property)
            await _patientRepository.UpdateAsync(patient);

            return true;
        }


        public async Task<PatientDTO> GetPatientByUserId(Guid userId)
        {
            var patient = await _patientRepository.GetAll()
                .Include(p => p.User) // include ApplicationUser data
                .FirstOrDefaultAsync(p => p.UserId==userId.ToString());

            var patientDTO = new PatientDTO
            {
                Id = patient.Id,
                UserId = patient.UserId,
                FirstName = patient.User.FirstName,
                LastName = patient.User.LastName,
                Email = patient.User.Email,
                PhoneNumber = patient.User.PhoneNumber,
                DateOfBirth = patient.User.DateOfBirth,
                Gender = patient.Gender,
                ProfilePictureUrl = patient.User.ProfilePictureUrl,
                IllnessHistory = patient.IllnessHistory,
                IsBlocked = patient.User.IsBlocked
            };
            return patientDTO;
        }
    }
}
