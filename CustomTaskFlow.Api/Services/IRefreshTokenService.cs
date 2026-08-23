
namespace CustomTaskFlow.Api.Services
{
    public interface IRefreshTokenService
    {
        string GenerateRefreshToken();
        string HashRefreshToken(string Referesh);
    }
}
