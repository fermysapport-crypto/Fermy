using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Fermy_BackEnd.Models.Data
{
    public class Plan
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public int DurationInDays { get; set; }
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Company> Companies { get; set; }
    }

}
