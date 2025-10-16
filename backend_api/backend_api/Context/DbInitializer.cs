using backend_api.Models;
using Microsoft.AspNetCore.Identity;
using NuGet.Protocol;

namespace backend_api.Context
{
    public static class DbInitializer
    {

        public static async Task SeedDoctorAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ClinicDbContext context)
        {
            // -------------------------
            // 1. Seed Doctor Role
            // -------------------------
            const string doctorRole = "Doctor";
            if (!await roleManager.RoleExistsAsync(doctorRole))
            {
                await roleManager.CreateAsync(new IdentityRole(doctorRole));
            }

            // -------------------------
            // 2. Seed Doctor User
            // -------------------------
            var doctorEmail = "doctor@demo.com";
            if (await userManager.FindByEmailAsync(doctorEmail) == null)
            {
                Console.WriteLine("Seeding doctor...2");

                var doctorUser = new ApplicationUser
                {
                    UserName = doctorEmail,
                    Email = doctorEmail,
                    FirstName = "Mritunjay",
                    LastName = "Pandit",
                    DateOfBirth = new DateTime(1980, 5, 15),
                    CountryCode = "+91",
                    PhoneNumber = "9834563985",
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    ProfilePictureUrl = "",
                    IsBlocked = false,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(doctorUser, "Doctor@123");
                Console.WriteLine("Seeding doctor...3"); 
                Console.WriteLine(result);
               
                if (result.Succeeded)
                {
                    Console.WriteLine("Seeding doctor...4");
                    await userManager.AddToRoleAsync(doctorUser, doctorRole);

                    // Create Doctor entity + DoctorSetting
                    var doctor = new Doctor
                    {
                        UserId = doctorUser.Id,
                        Specialty = "Cardiologist",
                        About = "Experienced cardiologist with 15 years of practice.",
                        CreatedAt = DateTime.UtcNow,
                        Setting = new DoctorSetting
                        {
                            ClinicStartTime = new TimeSpan(9, 0, 0),
                            ClinicEndTime = new TimeSpan(17, 0, 0),
                            SlotDurationMinutes = 60,
                            AdvanceBookingDays = 45,
                            CreatedAt = DateTime.UtcNow
                        }
                    };
                    Console.WriteLine("Seeding doctor...5");
                    Console.WriteLine(context.Doctors.Add(doctor));
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
