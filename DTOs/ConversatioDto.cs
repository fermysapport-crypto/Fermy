using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.DTOs
{
    public class ConversationDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<MessageDto> Messages { get; set; }
    }

    public class CreateConversationDto
    {
        public string Title { get; set; }
        [Required(ErrorMessage = "User ID is required")]
        public Guid UserId { get; set; }
    }
}
