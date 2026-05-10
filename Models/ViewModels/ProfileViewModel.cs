using System.ComponentModel.DataAnnotations;

namespace EdUCRequest.Models.ViewModels
{
    public class ProfileViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Student ID")]
        public string StudentId { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Course/Program")]
        public string Course { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        [Display(Name = "Year Level")]
        public int YearLevel { get; set; }

        [Display(Name = "Member Since")]
        public DateTime CreatedAt { get; set; }
    }

    public class ChangePasswordViewModel
    {
        public int UserId { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current Password")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        [Display(Name = "Confirm New Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}