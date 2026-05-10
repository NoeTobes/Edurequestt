using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EdUCRequest.Models.ViewModels
{
    public class ScholarshipManageViewModel
    {
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Requirements { get; set; } = string.Empty;

        [Required]
        public string Benefits { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }
    }
}