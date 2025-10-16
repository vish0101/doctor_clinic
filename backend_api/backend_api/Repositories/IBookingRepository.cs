using backend_api.Models;

namespace backend_api.Repositories
{
    public interface IBookingRepository:ICommonRepository<Booking>
    {
        //Task<Booking> AddAsync(Booking booking);
        Task<Booking?> GetByIdAsync(int id);
        Task<List<Booking>> GetByPatientIdAsync(string patientUserId);
    }
}
