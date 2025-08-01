using System.IdentityModel.Tokens.Jwt;
using E_CommerceAPI.DTOs.Auth;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.Interfaces.IUtils;
using E_CommerceAPI.Repositories;

namespace E_CommerceAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserRepository _userRepository;
        private readonly IEncryptionService _encryptionService;
        private readonly ITokenService _tokenService;

        public AuthService(UserRepository userRepo,
                            IEncryptionService encryptionService,
                            ITokenService tokenService)
        {
            _userRepository = userRepo;
            _encryptionService = encryptionService;
            _tokenService = tokenService;
        }
        public async Task<UserLoginResponseDto> LoginUser(UserLoginRequestDto loginRequest)
        {
            var currUser = await _userRepository.GetByUsernameAsync(loginRequest.UserName) ??
                                throw new KeyNotFoundException($"There is no such user {loginRequest.UserName} or user is deleted");
            var isValid = _encryptionService.VerifyPassword(loginRequest.Password, currUser.Password);
            if (!isValid)
                throw new Exception("Invalid Credentials");

            var token = await _tokenService.GenerateToken(currUser);
            var refreshToken = _tokenService.GenerateRefreshToken(currUser);

            currUser.RefreshToken = refreshToken;
            currUser.RefreshTokenExpiry = DateTime.UtcNow.AddDays(5);
            await _userRepository.UpdateAsync(currUser.UserId, currUser);

            return new UserLoginResponseDto
            {
                UserId = currUser.UserId,
                UserName = currUser.UserName,
                Role = currUser.Role,
                AccessToken = token,
                RefreshToken = refreshToken
            };
        }

        public async Task<string> Logout(string username, string accessToken)
        {
            var user = await _userRepository.GetByUsernameAsync(username);

            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _userRepository.UpdateAsync(user.UserId, user);

            var tokenExpiry = GetTokenExpiry(accessToken);
            _tokenService.LogoutToken(accessToken, tokenExpiry);

            return $"User with username {username} logged out successfully.";
        }

        private DateTime GetTokenExpiry(string accessToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.ReadJwtToken(accessToken).ValidTo;
        }

        public async Task<UserLoginResponseDto> RefreshToken(string username, string refreshToken)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user.RefreshToken != refreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
                throw new Exception("Invalid User or expired refresh token.");

            var newToken = await _tokenService.GenerateToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken(user);

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user.UserId, user);

            return new UserLoginResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                AccessToken = newToken,
                RefreshToken = newRefreshToken,
            };
        }
    }
}