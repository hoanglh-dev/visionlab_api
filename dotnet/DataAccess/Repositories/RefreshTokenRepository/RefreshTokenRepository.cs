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

        public async Task<bool> Rotate(RefreshToken current, RefreshToken replacement)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                // Only one concurrent request can revoke the active row.
                var affected = await _context.RefreshTokens
                    .Where(t => t.Id == current.Id && t.RevokedAt == null)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(t => t.RevokedAt, replacement.CreatedAt)
                        .SetProperty(t => t.ReplacedByTokenId, replacement.Id));

                if (affected != 1)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                _context.RefreshTokens.Add(replacement);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            });
        }

        public async Task PurgeExpired(DateTime before)
        {
            await _context.RefreshTokens.Where(t => t.ExpiresAt < before).ExecuteDeleteAsync();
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
