using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Models.Entities
{
    public class QueueTicket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QueueNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TicketDate { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(255)]
        public string Purpose { get; set; } = string.Empty;

        public QueueStatus Status { get; set; } = QueueStatus.Waiting;

        public DateTime? CalledAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}