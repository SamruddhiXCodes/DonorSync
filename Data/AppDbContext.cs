using Microsoft.EntityFrameworkCore;
using BloodDonorFinder.Models;

namespace BloodDonorFinder.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Donor> Donors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Donor>().HasData(
                new Donor { Id = 1, Name = "Rahul Sharma", BloodGroup = "O+", City = "Ahmedabad", ContactNumber = "9876543210", IsAvailable = true, LastDonationDate = new DateTime(2025, 3, 10) },
                new Donor { Id = 2, Name = "Priya Patel", BloodGroup = "A+", City = "Ahmedabad", ContactNumber = "9876543211", IsAvailable = true, LastDonationDate = new DateTime(2025, 5, 15) },
                new Donor { Id = 3, Name = "Amit Verma", BloodGroup = "B+", City = "Surat", ContactNumber = "9876543212", IsAvailable = false, LastDonationDate = new DateTime(2025, 1, 20) },
                new Donor { Id = 4, Name = "Sneha Joshi", BloodGroup = "O-", City = "Ahmedabad", ContactNumber = "9876543213", IsAvailable = true, LastDonationDate = new DateTime(2025, 6, 1) },
                new Donor { Id = 5, Name = "Karan Mehta", BloodGroup = "AB+", City = "Vadodara", ContactNumber = "9876543214", IsAvailable = true, LastDonationDate = new DateTime(2025, 4, 5) },
                new Donor { Id = 6, Name = "Neha Desai", BloodGroup = "A-", City = "Ahmedabad", ContactNumber = "9876543215", IsAvailable = true, LastDonationDate = new DateTime(2025, 2, 18) },
                new Donor { Id = 7, Name = "Vikram Singh", BloodGroup = "B-", City = "Surat", ContactNumber = "9876543216", IsAvailable = true, LastDonationDate = new DateTime(2025, 5, 25) },
                new Donor { Id = 8, Name = "Pooja Iyer", BloodGroup = "O+", City = "Rajkot", ContactNumber = "9876543217", IsAvailable = true, LastDonationDate = new DateTime(2025, 3, 30) },
                new Donor { Id = 9, Name = "Rohan Gupta", BloodGroup = "AB-", City = "Ahmedabad", ContactNumber = "9876543218", IsAvailable = false, LastDonationDate = new DateTime(2024, 12, 10) },
                new Donor { Id = 10, Name = "Ananya Rao", BloodGroup = "O+", City = "Vadodara", ContactNumber = "9876543219", IsAvailable = true, LastDonationDate = new DateTime(2025, 6, 10) }
            );
        }
    }
}
