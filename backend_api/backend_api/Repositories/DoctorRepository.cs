using backend_api.Context;
using backend_api.Models;

namespace backend_api.Repositories
{
    public class DoctorRepository:CommonRepository<Doctor>, IDoctorRepository
    {
        private readonly ClinicDbContext _context;
        public DoctorRepository(ClinicDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
