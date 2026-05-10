using Microsoft.EntityFrameworkCore;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<DocumentPrice> DocumentPrices { get; set; }
        public DbSet<DocumentRequest> DocumentRequests { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Scholarship> Scholarships { get; set; }
        public DbSet<ScholarshipApplication> ScholarshipApplications { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<ChatConversation> ChatConversations { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<OfficePulse> OfficePulses { get; set; }
        public DbSet<AppointmentSlot> AppointmentSlots { get; set; }
        public DbSet<AppointmentBooking> AppointmentBookings { get; set; }
        public DbSet<QueueTicket> QueueTickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<QueueTicket>().HasIndex(q => new { q.TicketDate, q.QueueNumber }).IsUnique();
            modelBuilder.Entity<QueueTicket>().HasIndex(q => new { q.UserId, q.TicketDate }).IsUnique();
            modelBuilder.Entity<ChatConversation>().HasIndex(c => c.UserId).IsUnique();
            modelBuilder.Entity<AppointmentBooking>().HasIndex(b => new { b.SlotId, b.UserId }).IsUnique();

            // Seed Admin
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                StudentId = "ADMIN-001",
                FullName = "System Administrator",
                Email = "admin@edurequest.edu.ph",
                Course = "Administration",
                YearLevel = 1,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });

            // Seed Document Prices
            modelBuilder.Entity<DocumentPrice>().HasData(
                new DocumentPrice { Id = 1, DocumentType = "Transcript of Records", Price = 150.00m },
                new DocumentPrice { Id = 2, DocumentType = "Certificate of Enrollment", Price = 50.00m },
                new DocumentPrice { Id = 3, DocumentType = "Certificate of Good Moral", Price = 50.00m },
                new DocumentPrice { Id = 4, DocumentType = "Diploma", Price = 200.00m },
                new DocumentPrice { Id = 5, DocumentType = "Honorable Dismissal", Price = 100.00m },
                new DocumentPrice { Id = 6, DocumentType = "Certificate of Grades", Price = 50.00m },
                new DocumentPrice { Id = 7, DocumentType = "Authentication", Price = 100.00m }
            );

            // Seed Office Pulse
            modelBuilder.Entity<OfficePulse>().HasData(new OfficePulse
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
            });
        }
    }
}