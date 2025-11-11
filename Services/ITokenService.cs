using Fermy_BackEnd.Models.Data;

namespace Fermy_BackEnd.Services
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
