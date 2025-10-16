using backend_api.Models;

namespace backend_api.Repositories
{
    public interface IPatientRepository: ICommonRepository<Patient>
    {
        //public Task<List<Patient>> GetAllWithUsersAsync();
    }
}
