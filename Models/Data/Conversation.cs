using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class Conversation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public Guid User_Id { get; set; }

        public virtual User User { get; set; }
        public virtual List<Message>? Messages { get; set; }
    }
}
