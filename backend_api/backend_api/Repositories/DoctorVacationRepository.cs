using backend_api.Context;
using backend_api.Models;

namespace backend_api.Repositories
{
    public class DoctorVacationRepository:CommonRepository<DoctorVacation>, IDoctorVacationRepository
    {
        private readonly ClinicDbContext _context;
        public DoctorVacationRepository(ClinicDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
