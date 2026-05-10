using System.ComponentModel.DataAnnotations;

namespace EdUCRequest.Models.ViewModels
{
    public class AnnouncementViewModel
    {
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}