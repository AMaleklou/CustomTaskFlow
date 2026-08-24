using CustomTaskFlow.Api.Data;
using CustomTaskFlow.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomTaskFlow.Api.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _appDbContext;

        public RefreshTokenRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<RefreshToken> CreateAsync(RefreshToken refreshToken)
        {
            await _appDbContext.RefreshTokens.AddAsync(refreshToken);
            return refreshToken;
        }

        public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
        {
            return await _appDbContext.RefreshTokens
                     .Include(x => x.User)
                     .FirstOrDefaultAsync(x => x.TokenHash == tokenHash);
        }

        public async Task RotateAsync(RefreshToken oldToken, RefreshToken newToken)
        {
            await using var transaction = await _appDbContext.Database.BeginTransactionAsync();
            try
            {
                oldToken.IsRevoked = true;
                oldToken.RevokedAt = DateTime.UtcNow;

                await _appDbContext.RefreshTokens.AddAsync(newToken);

                await _appDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task SaveChangesAsync()
        {
            await _appDbContext.SaveChangesAsync();
        }
    }
}
