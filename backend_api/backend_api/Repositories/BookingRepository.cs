using backend_api.Context;
using backend_api.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_api.Repositories
{
    public class BookingRepository : CommonRepository<Booking>, IBookingRepository
    {
        private readonly ClinicDbContext _context;

        public BookingRepository(ClinicDbContext context) : base(context)
        {
             _context = context;
            
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Patient)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Booking>> GetByPatientIdAsync(string patientUserId)
        {
            return await _context.Bookings
                .Include(b => b.Patient)
                .Include(b => b.Payment)
                .Where(b => b.PatientUserId == patientUserId)
                .ToListAsync();
        }
    }
}
