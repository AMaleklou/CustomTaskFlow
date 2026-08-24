using CustomTaskFlow.Api.Models;

namespace CustomTaskFlow.Api.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken> CreateAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
        Task SaveChangesAsync();
        Task RotateAsync(RefreshToken oldToken, RefreshToken newToken);
    }
}
