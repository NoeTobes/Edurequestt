using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Models.Entities
{
    public class ScholarshipApplication
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string ScholarshipType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal Gwa { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal FamilyIncome { get; set; }

        public string Reason { get; set; } = string.Empty;
        public string? RequiredDocuments { get; set; }

        public ScholarshipStatus Status { get; set; } = ScholarshipStatus.UnderReview;
        public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}