using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;
using BCrypt.Net;

namespace EdUCRequest.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Check if already seeded
            if (context.Users.Any())
            {
                return; // Database has been seeded
            }

            // Seed Admin User
            var admin = new User
            {
                StudentId = "ADMIN-001",
                FullName = "System Administrator",
                Email = "admin@edurequest.edu.ph",
                Course = "Administration",
                YearLevel = 1,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(admin);

            // Seed Document Prices
            var documentPrices = new DocumentPrice[]
            {
                new DocumentPrice { DocumentType = "Transcript of Records", Price = 150.00m },
                new DocumentPrice { DocumentType = "Certificate of Enrollment", Price = 50.00m },
                new DocumentPrice { DocumentType = "Certificate of Good Moral", Price = 50.00m },
                new DocumentPrice { DocumentType = "Diploma", Price = 200.00m },
                new DocumentPrice { DocumentType = "Honorable Dismissal", Price = 100.00m },
                new DocumentPrice { DocumentType = "Certificate of Grades", Price = 50.00m },
                new DocumentPrice { DocumentType = "Authentication", Price = 100.00m }
            };
            context.DocumentPrices.AddRange(documentPrices);

            // Seed Office Pulse
            var officePulse = new OfficePulse
            {
                Id = 1,
                IsOnline = true,
                DepartmentName = "Registrar & Accounting Office",
                IsOpen = true,
                OfficeHours = "8:00 AM - 5:00 PM (Monday-Friday)",
                QueueCount = 0,
                QueueCapacity = 50,
                QueueLabel = "Low Traffic",
                WaitingMinutes = 15,
                AppointmentSlots = 8,
                UpdatedAt = DateTime.UtcNow
            };
            context.OfficePulses.Add(officePulse);

            context.SaveChanges();
        }
    }
}