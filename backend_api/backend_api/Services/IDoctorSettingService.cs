using backend_api.DTOs;
using backend_api.Models;

namespace backend_api.Services
{
    public interface IDoctorSettingService
    {
        Task<DoctorSettingResponseDTO?> GetDoctorSettingAsync();
        Task<DoctorSetting> UpdateDoctorSettingAsync(UpdateDoctorSettingDTO dto);
        Task<bool> CheckConflictAsync(CheckDoctorSettingConflictDTO dto);

    }
}
