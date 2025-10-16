using backend_api.DTOs;
using backend_api.Models;
using backend_api.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend_api.Services
{
    public class DoctorService:IDoctorService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDoctorSettingRepository _doctorSettingRepository;

        public DoctorService(IPatientRepository patientRepository, 
            IDoctorRepository doctorRepository,
            UserManager<ApplicationUser> userManager, 
            IDoctorSettingRepository doctorSettingRepository)
        {
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
            _userManager = userManager;
            _doctorSettingRepository = doctorSettingRepository;
        }

        public async Task<List<PatientDTO>> GetAllPatientsAsync()
        {
            var patients = await _patientRepository.GetAll()
                .Include(p => p.User) // Include related ApplicationUser
                .Select(p =>
                new PatientDTO
                {
                    // From Patient
                    Id = p.Id,
                    UserId = p.UserId,
                    Gender = p.Gender,
                    IllnessHistory = p.IllnessHistory,

                    // From ApplicationUser
                    
                    FirstName = p.User.FirstName,
                    LastName = p.User.LastName,
                    Email = p.User.Email,
                    PhoneNumber = p.User.PhoneNumber,
                    ProfilePictureUrl = p.User.ProfilePictureUrl,
                    IsBlocked = p.User.IsBlocked
                })
                .ToListAsync();

            return patients;
        }


        public async Task<bool> BlockUnblockPatientAsync(Guid patientId)
        {
            var user = await _userManager.FindByIdAsync(patientId.ToString());
            if (user == null)
                return false;

            // Toggle block/unblock
            user.IsBlocked = !user.IsBlocked;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }


       

    }
}
