using System.ComponentModel.DataAnnotations;

namespace EdUCRequest.Models.Entities
{
	public class DocumentPrice
	{
		[Key]
		public int Id { get; set; }

		[Required, StringLength(100)]
		public string DocumentType { get; set; } = string.Empty;

		[Required]
		public decimal Price { get; set; }
	}
}