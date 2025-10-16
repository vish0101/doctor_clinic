using backend_api.JWT;
using backend_api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace backend_api.Context
{


    public class ClinicDbContext : IdentityDbContext<ApplicationUser>
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
            : base(options) { }

        // DbSets
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorSetting> DoctorSettings { get; set; }
        public DbSet<DoctorVacation> DoctorVacations { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ======================
            // Enum-to-String Conversions
            // ======================
            builder.Entity<Patient>()
                .Property(p => p.Gender)
                .HasConversion<string>();

            builder.Entity<Booking>()
                .Property(b => b.Status)
                .HasConversion<string>();

            builder.Entity<Payment>()
                .Property(p => p.Status)
                .HasConversion<string>();

            // ======================
            // Relationships
            // ======================

            // Patient -> Booking (one-to-many)
            builder.Entity<Booking>()
                .HasOne(b => b.Patient)
                .WithMany()
                .HasForeignKey(b => b.PatientUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking -> Payment (one-to-one)
            builder.Entity<Booking>()
                .HasOne(b => b.Payment)
                .WithOne(p => p.Booking)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Doctor -> DoctorSetting (one-to-one)
            builder.Entity<Doctor>()
                .HasOne(d => d.Setting)
                .WithOne(s => s.Doctor)
                .HasForeignKey<DoctorSetting>(s => s.DoctorId)  // Make sure DoctorId exists in DoctorSetting
                .OnDelete(DeleteBehavior.Cascade);

            // DoctorSetting -> DoctorVacation (one-to-many)
            builder.Entity<DoctorVacation>()
                .HasOne(v => v.DoctorSetting)
                .WithMany(s => s.Vacations)
                .HasForeignKey(v => v.DoctorSettingId)
                .OnDelete(DeleteBehavior.Cascade);

            // ApplicationUser -> RefreshToken (one-to-many)
            builder.Entity<RefreshToken>()
                .HasOne(r => r.User)
                .WithMany(u => u.RefreshTokens)  // specify the collection
                .HasForeignKey(r => r.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

        }

    }

}
