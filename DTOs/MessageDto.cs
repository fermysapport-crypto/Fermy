using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.DTOs
{
    public class MessageDto
    {
        public Guid Id { get; set; }
        public string Role { get; set; }
        public string Content { get; set; }
        public string? SourceDocs { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateMessageDto
    {
        public string Role { get; set; }
        public string Content { get; set; }
        [Required(ErrorMessage = "Conversation ID is required")]
        public int ConversationId { get; set; }
    }
}
