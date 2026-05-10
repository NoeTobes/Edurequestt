using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Models.Entities
{
    public class DocumentRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string DocumentType { get; set; } = string.Empty;

        [Required, Range(1, 10)]
        public int Quantity { get; set; } = 1;

        public string? Purpose { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [Required, StringLength(50)]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string ReferenceNumber { get; set; } = string.Empty;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public string? AdminNotes { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}