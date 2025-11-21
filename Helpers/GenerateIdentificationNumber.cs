using Fermy_BackEnd.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace Fermy_BackEnd.Helpers
{
    public class GenerateIdentificationNumber
    {
        private readonly DbEntity _context;
        public GenerateIdentificationNumber(DbEntity context) {
            _context = context;
        }
        public async Task<string> IdentificationNumber()
        {
            var lastUser = await _context.Users
                .OrderByDescending(u => EF.Property<string>(u, "IdentificationNumber"))
                .FirstOrDefaultAsync();

            int next = 1;

            if (lastUser != null && !string.IsNullOrWhiteSpace(lastUser.IdentificationNumber))
            {
                string number = lastUser.IdentificationNumber.Substring(1);
                if (int.TryParse(number, out int parsed))
                    next = parsed + 1;
            }

            return $"E{next:D4}";
        }

    }
}
