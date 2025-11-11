using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class Message
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Message content is required")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Role is required (User or AI)")]
        public string Role { get; set; }
        public string? SourceDocs { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public int ConversationId { get; set; }

        public virtual Conversation Conversation { get; set; }
    }
}
