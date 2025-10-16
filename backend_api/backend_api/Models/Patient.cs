using backend_api.Models;
using Microsoft.DotNet.Scaffolding.Shared;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace backend_api.Models
{
    public enum Gender
    {
        Male=0,   // 0
        Female=1, // 1
        Other=2   // 2
    }
    public class Patient
    {
        public int Id { get; set; }

        // Link to AspNetUsers table
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public Gender Gender { get; set; }
        public string IllnessHistory { get; set; }
    }

   

}

//protected override void OnModelCreating(ModelBuilder modelBuilder)
//{
//    base.OnModelCreating(modelBuilder);

//    modelBuilder.Entity<Patient>()
//        .Property(p => p.Gender)
//        .HasConversion<string>(); // store as string
//}
//Database column type: nvarchar(or varchar depending on provider)
//Stored values: "Male", "Female", "Other"

//✅ Pros: Human - readable in database
