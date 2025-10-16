using backend_api.DTOs;

namespace backend_api.Services
{
    public interface IDoctorVacationService
    {
        Task<List<DoctorVacationResponseDTO>> GetVacationsAsync();
        Task<DoctorVacationResponseDTO> AddVacationAsync(DoctorVacationDTO dto);
        Task<bool> DeleteVacationAsync(int id);
    }
}
