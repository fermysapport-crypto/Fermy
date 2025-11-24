namespace Fermy_BackEnd.DTOs
{
    public class ArticleDto
    {
        public string ArticleNumber { get; set; }
        public string Title { get; set; }
        public string FullText { get; set; }
        public Guid LawId { get; set; }
    }
}
