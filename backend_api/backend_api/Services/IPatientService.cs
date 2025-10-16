using backend_api.DTOs;

namespace backend_api.Services
{
    public interface IPatientService
    {
        Task<PatientDTO> GetPatientByUserId(Guid userId);
        Task<bool> UpdatePatientProfile(string userId, PatientProfileUpdateDTO profile);
    }
}
