using DataAccess.Models;

namespace DataAccess.Repositories.RefreshTokenRepository
{
    public interface IRefreshTokenRepository
    {
        Task Add(RefreshToken token);
        Task<RefreshToken?> GetByHash(string hash);
        Task Update(RefreshToken token);
        Task<bool> Rotate(RefreshToken current, RefreshToken replacement);
        Task RevokeAll(Guid accountId);
        Task PurgeExpired(DateTime before);
    }
}
