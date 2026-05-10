using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Models.Entities
{
    public class AppointmentBooking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SlotId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(255)]
        public string Purpose { get; set; } = string.Empty;

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        public string? Notes { get; set; }

        public DateTime BookedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("SlotId")]
        public virtual AppointmentSlot? Slot { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}