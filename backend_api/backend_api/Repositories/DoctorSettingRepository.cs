using backend_api.Context;
using backend_api.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_api.Repositories;

public class DoctorSettingRepository:CommonRepository<DoctorSetting>, IDoctorSettingRepository
{
    private readonly ClinicDbContext _context;
    public DoctorSettingRepository(ClinicDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<DoctorSetting?> GetAsync()
    {
        return await _context.DoctorSettings.FirstOrDefaultAsync();
    }
}
