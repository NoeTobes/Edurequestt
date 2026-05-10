using System.ComponentModel.DataAnnotations;

namespace EdUCRequest.Models.ViewModels
{
    public class ScholarshipTypeConfig
    {
        public int MinGwa { get; set; }
        public decimal MaxIncome { get; set; }
        public string Benefits { get; set; } = string.Empty;
    }

    public class ScholarshipApplicationViewModel
    {
        [Required]
        public string ScholarshipType { get; set; } = string.Empty;

        [Required]
        [Range(60, 100)]
        public decimal Gwa { get; set; }

        [Required]
        [Range(0, 9999999)]
        public decimal FamilyIncome { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;

        public Dictionary<string, ScholarshipTypeConfig> ScholarshipTypes { get; set; } = new();
    }
}