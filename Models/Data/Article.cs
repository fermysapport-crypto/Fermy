using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class Article
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Article number is required")]
        public string ArticleNumber { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Full text is required")]
        public string FullText { get; set; }

        [Required]
        public Guid LawId { get; set; }

        public virtual Law Law { get; set; }
    }
}
