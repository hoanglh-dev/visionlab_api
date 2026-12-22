using DataAccess.Models;

namespace DataAccess.Repositories.RefreshTokenRepository
{
    public interface IRefreshTokenRepository
    {
        Task Add(RefreshToken token);
        Task<RefreshToken?> GetByHash(string hash);
        Task Update(RefreshToken token);
        Task RevokeAll(Guid accountId);
    }
}
