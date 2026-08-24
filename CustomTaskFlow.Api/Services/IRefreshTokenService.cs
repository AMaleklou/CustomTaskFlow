
using CustomTaskFlow.Api.DTOs;

namespace CustomTaskFlow.Api.Services
{
    public interface IRefreshTokenService
    {
        string GenerateRefreshToken();
        string HashRefreshToken(string Referesh);
        Task<LoginResponseDto?> RefreshAsync(string refreshToken);
    }
}
