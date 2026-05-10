using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EdUCRequest.Models.Entities
{
    public class ChatConversation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;
        public int AdminUnread { get; set; } = 0;
        public int StudentUnread { get; set; } = 0;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public virtual ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }
}