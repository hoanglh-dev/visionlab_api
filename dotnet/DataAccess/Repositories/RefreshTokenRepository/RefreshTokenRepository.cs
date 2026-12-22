using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.RefreshTokenRepository
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly VisionlabContext _context;

        public RefreshTokenRepository(VisionlabContext context)
        {
            _context = context;
        }

        public async Task Add(RefreshToken token)
        {
            _context.RefreshTokens.Add(token);
            await _context.SaveChangesAsync();
        }

        public Task<RefreshToken?> GetByHash(string hash)
        {
            return _context.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash);
        }

        public async Task Update(RefreshToken token)
        {
            _context.RefreshTokens.Update(token);
            await _context.SaveChangesAsync();
        }

        public async Task RevokeAll(Guid accountId)
        {
            var now = DateTime.UtcNow;
            await _context.RefreshTokens
                .Where(t => t.AccountId == accountId && t.RevokedAt == null)
                .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.RevokedAt, now));
        }
    }
}
