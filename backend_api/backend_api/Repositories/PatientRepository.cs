using backend_api.Context;
using backend_api.DTOs;
using backend_api.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_api.Repositories
{
    public class PatientRepository: CommonRepository<Patient>,IPatientRepository
    {
        public readonly ClinicDbContext _context;
        public PatientRepository(ClinicDbContext context) : base(context)
        {
            _context = context;
        }
    
    }
}
