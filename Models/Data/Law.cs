using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class Law
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Law title is required")]
        public string Title { get; set; }

        public string? Version { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PublishedDate { get; set; }

        public virtual List<Article>? Articles { get; set; }
    }
}
