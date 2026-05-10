using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EdUCRequest.Models.Entities
{
    public enum PaymentTransactionStatus
    {
        Pending = 1,
        Completed = 2
    }

    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RequestId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; } = string.Empty;

        [StringLength(30)]
        public string ReferenceNumber { get; set; } = string.Empty;

        public PaymentTransactionStatus Status { get; set; } = PaymentTransactionStatus.Pending;

        public DateTime? PaymentDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("RequestId")]
        public virtual DocumentRequest? DocumentRequest { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}