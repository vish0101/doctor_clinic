using backend_api.Models;

namespace backend_api.Repositories
{
    public interface IDoctorSettingRepository:ICommonRepository<DoctorSetting>
    {
        Task<DoctorSetting?> GetAsync();
    }
}
