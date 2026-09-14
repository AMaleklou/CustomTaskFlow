using CustomTaskFlow.Api.Common;
using CustomTaskFlow.Api.DTOs;
using CustomTaskFlow.Api.Repositories;
using CustomTaskFlow.Api.Models;
using AutoMapper;
using CustomTaskFlow.Api.Enums;
using Microsoft.Extensions.Caching.Memory;
using CustomTaskFlow.Api.Caching;

namespace CustomTaskFlow.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IJwtService _jwtService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ICacheService _cacheService;


        public UserService(
            IUserRepository userRepository,
            IMapper mapper,
            IJwtService jwtService,
            IRefreshTokenService refreshTokenService,
            IRefreshTokenRepository refreshTokenRepository,
            ICacheService cacheService
            ) 
        { 
          _userRepository = userRepository;
            _mapper = mapper;
            _jwtService = jwtService;
            _refreshTokenService = refreshTokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _cacheService = cacheService;
        }

        public async Task<ApiResponse<PagedResult<UserResponseDto>>> GetAllAsync(int pageNumber, int pageSize, string? search)
        {
            if (pageNumber < 1)
            {
                return ApiResponse<PagedResult<UserResponseDto>>.ErrorResponse([$"Invalid page number {pageNumber}"], "Invalid PageNumber");
            }

            if (pageSize < 1 || pageSize > 50)
            {
                return ApiResponse<PagedResult<UserResponseDto>>.ErrorResponse([$"Invalid page size {pageSize}"], "Invalid PageSize");
            }
            
            var keyVer = GetCurrentUserCacheVersion("users:version");
            var cacheKey = $"user:v{keyVer}:p{pageNumber}:s{pageSize}:q={search}";                    
            var cacheOptions = new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(15),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            };

            var result = await _cacheService.GetOrCreateAsync<PagedResult<UserResponseDto>>(cacheKey
                , async() =>
                {
                    var userQuery = await  _userRepository.GetAllAsync(pageNumber, pageSize, search);
                    var dbResult = new PagedResult<UserResponseDto>
                    {
                        Items = _mapper.Map<List<UserResponseDto>>(userQuery.Items),
                        PageNumber = userQuery.PageNumber,
                        PageSize = userQuery.PageSize,
                        TotalCount = userQuery.TotalCount,
                        TotalPages = userQuery.TotalPages,
                    };
                    return dbResult;
                }
             , cacheOptions
            );
            return ApiResponse<PagedResult<UserResponseDto>>.SuccessResponse(result,"All Users fetched successfully");
        }

        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return ApiResponse<LoginResponseDto>.ErrorResponse([$"Invalid email or password"], "Invalid email or password");
            }

            var token = _jwtService.GenerateToken(user);

            var refreshToken = _refreshTokenService.GenerateRefreshToken();

            var refreshTokenHash = _refreshTokenService.HashRefreshToken(refreshToken);

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = refreshTokenHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
            await _refreshTokenRepository.CreateAsync(refreshTokenEntity);
            await _refreshTokenRepository.SaveChangesAsync();

            var result = new LoginResponseDto
            {
                Token = token,
                UserEmail = user.Email,
                UserName = user.UserName,
                RefreshToken = refreshToken,
            };

            return ApiResponse<LoginResponseDto>.SuccessResponse(result, "Login successful");
        }

        public async Task<ApiResponse<UserResponseDto>> RegisterAsync(RegisterDTO dto)
        {
            var userNameCheck = await _userRepository.GetByUserNameAsync(dto.UserName);
            var userEmailCheck = await _userRepository.GetByEmailAsync(dto.Email);
            if (userEmailCheck != null )
            {
                return ApiResponse<UserResponseDto>.ErrorResponse([$"User With Email {dto.Email} Already Exists"] , "User Already Exists");
            }

            if ( userNameCheck != null)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse([$"User With Username {dto.UserName} Already Exists"], "User Already Exists");
            }

            var user = new User()
            {
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password) ,    
                CreatedAt = DateTime.UtcNow
            };
            var addedUser = await _userRepository.CreateAsync(user);
           
            IncrementUserCacheVersion("users:version");

            var result = _mapper.Map<UserResponseDto>(addedUser);
            return ApiResponse<UserResponseDto>.SuccessResponse(result, "user created successfully");
        }

        public async Task<ApiResponse<UserResponseDto>> UpdateRoleAsync(int id, UpdateUserRoleDto dto)
        {
            var user = await _userRepository.GetByIdForUpdateAsync(id);
            if (user == null)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(["User not found"],"User not found");
            }
            if (!Enum.TryParse<UserRole>(dto.Role, true, out var newRole))
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(["Invalid role"],"Invalid role");
            }
            var adminCount = await _userRepository.GetAdminCountAsync();

            if (user.Role == UserRole.Admin && newRole != UserRole.Admin && adminCount <= 1)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(["Cannot remove the last administrator"],"Unable to update role");
            }

            user.Role = newRole;

            await _userRepository.SaveChangesAsync();
            IncrementUserCacheVersion("users:version");

            var response = _mapper.Map<UserResponseDto>(user);
            return ApiResponse<UserResponseDto>.SuccessResponse(response, "User Role updated successfully");

        }

        protected int GetCurrentUserCacheVersion(string key)
        {
            var version = _cacheService.Get<int>(key);
            if (version == 0)
            {
                _cacheService.Set(key, 1, new MemoryCacheEntryOptions());
                return 1;
            }
            return version;
        }

        protected void IncrementUserCacheVersion (string key)
        {
            var version = _cacheService.Get<int>(key);

            if (version == 0)
            {
                _cacheService.Set(key,1,new MemoryCacheEntryOptions());
                return;
            }
            _cacheService.Set(key,version + 1,new MemoryCacheEntryOptions());
        }

    }
}
