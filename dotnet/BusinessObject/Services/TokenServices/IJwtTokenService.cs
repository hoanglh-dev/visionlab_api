using DataAccess.Models;

namespace BusinessObject.Services.TokenServices
{
    public interface IJwtTokenService
    {
        string Generate(Account account);
    }
}
