
using CustomTaskFlow.Api.DTOs;
using CustomTaskFlow.Api.Models;
using CustomTaskFlow.Api.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace CustomTaskFlow.Api.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IJwtService _jwtService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public RefreshTokenService (
            IJwtService jwtService ,
            IRefreshTokenRepository refreshTokenRepository
            )
        {
            _jwtService = jwtService;
            _refreshTokenRepository = refreshTokenRepository;
        }


        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        public string HashRefreshToken(string RefershToke)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(RefershToke);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public async Task<LoginResponseDto?> RefreshAsync(string refreshToken)
        {
            var tokenHash = HashRefreshToken(refreshToken);

            var storedToken = await _refreshTokenRepository
                .GetByTokenHashAsync(tokenHash);

            if (storedToken == null)
            {
                return null;
            }
            if (storedToken.IsRevoked || storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                return null;
            }
           
                var newToken =  _jwtService.GenerateToken(storedToken.User);
                var newRefreshToken = GenerateRefreshToken();

                var newRefreshTokenHash = HashRefreshToken(newRefreshToken);

                var newRefreshTokenEntity = new RefreshToken
                {
                    UserId = storedToken.UserId,
                    TokenHash = newRefreshTokenHash,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                };

            await _refreshTokenRepository.RotateAsync(storedToken,newRefreshTokenEntity);

            return new LoginResponseDto
                {
                    Token = newToken,
                    UserName =storedToken.User.UserName,
                    UserEmail = storedToken.User.Email,
                    RefreshToken = newRefreshToken,
                };
        }
    }
}
