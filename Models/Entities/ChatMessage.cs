using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Models.Entities
{
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ConversationId { get; set; }

        [Required]
        public int SenderId { get; set; }

        public SenderRole SenderRole { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("ConversationId")]
        public virtual ChatConversation? Conversation { get; set; }

        [ForeignKey("SenderId")]
        public virtual User? Sender { get; set; }
    }
}