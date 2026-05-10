using System.ComponentModel.DataAnnotations;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Models.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string StudentId { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Course { get; set; } = string.Empty;

        [Range(1, 5)]
        public int YearLevel { get; set; }

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Student;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<DocumentRequest> DocumentRequests { get; set; } = new List<DocumentRequest>();
        public virtual ICollection<ScholarshipApplication> ScholarshipApplications { get; set; } = new List<ScholarshipApplication>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public virtual ICollection<QueueTicket> QueueTickets { get; set; } = new List<QueueTicket>();
        public virtual ICollection<AppointmentBooking> AppointmentBookings { get; set; } = new List<AppointmentBooking>();
        public virtual ChatConversation? ChatConversation { get; set; }
        public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
        public virtual ICollection<Scholarship> Scholarships { get; set; } = new List<Scholarship>();
    }
}