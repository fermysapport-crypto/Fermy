namespace Fermy_BackEnd.DTOs
{
    public class LawDto
    {
        public string Title { get; set; }
        public string? Version { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? PublishedDate { get; set; }
    }
}
