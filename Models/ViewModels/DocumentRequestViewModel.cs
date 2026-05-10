using System.ComponentModel.DataAnnotations;
using EdUCRequest.Models.Entities;

namespace EdUCRequest.Models.ViewModels
{
    public class DocumentRequestViewModel
    {
        public int EditRequestId { get; set; }

        [Required]
        [Display(Name = "Document Type")]
        public string DocumentType { get; set; } = string.Empty;

        [Required]
        [Range(1, 10)]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Purpose")]
        public string? Purpose { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = string.Empty;

        public List<DocumentPrice> DocumentTypes { get; set; } = new();
        public string[] PaymentMethods { get; set; } = Array.Empty<string>();
    }
}