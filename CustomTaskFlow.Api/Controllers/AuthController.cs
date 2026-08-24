using CustomTaskFlow.Api.DTOs;
using CustomTaskFlow.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomTaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IRefreshTokenService _refreshTokenService;

        public AuthController(
            IUserService userService,
            IRefreshTokenService refreshTokenService
            ) 
        { 
          _userService = userService;
            _refreshTokenService = refreshTokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
            var response = await _userService.RegisterAsync(dto);

            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var response = await _userService.LoginAsync(dto);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        {
            var response = await _refreshTokenService.RefreshAsync(dto.RefreshToken);
            if (response == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid or expired refresh token"
                });
            }
            return Ok(new
            {
                success = true,
                message = "Token refreshed successfully",
                data = response
            });
        }
    }
}
