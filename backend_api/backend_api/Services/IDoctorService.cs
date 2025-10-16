using backend_api.DTOs;
using backend_api.Models;

namespace backend_api.Services
{
    public interface IDoctorService
    {
        Task<List<PatientDTO>> GetAllPatientsAsync();
        Task<bool> BlockUnblockPatientAsync(Guid patientId);
        //Task<DoctorSetting> UpdateDoctorSettingAsync(UpdateDoctorSettingDTO dto);
        

    }
}
