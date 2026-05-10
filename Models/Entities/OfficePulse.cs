using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EdUCRequest.Models.Entities
{
    public class OfficePulse
    {
        [Key]
        public int Id { get; set; }

        public bool IsOnline { get; set; } = true;

        [Required, StringLength(255)]
        public string DepartmentName { get; set; } = "Registrar & Accounting Office";

        public bool IsOpen { get; set; } = true;

        [Required, StringLength(100)]
        public string OfficeHours { get; set; } = "8:00 AM - 5:00 PM (M-F)";

        public int QueueCount { get; set; } = 0;
        public int QueueCapacity { get; set; } = 50;

        [StringLength(100)]
        public string QueueLabel { get; set; } = "Low Traffic";

        public int WaitingMinutes { get; set; } = 15;
        public int AppointmentSlots { get; set; } = 8;
        public int? UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UpdatedBy")]
        public virtual User? UpdatedByUser { get; set; }
    }
}