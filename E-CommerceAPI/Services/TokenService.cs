using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using E_CommerceAPI.Interfaces.IUtils;
using E_CommerceAPI.models;
using E_CommerceAPI.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace E_CommerceAPI.Services
{
    public class TokenService : ITokenService
    {
        private readonly UserRepository _userRepository;
        private readonly SymmetricSecurityKey _securityKey;
        private readonly ConcurrentDictionary<string, DateTime> _logoutList = new();

        public TokenService(UserRepository userRepo,
                            IConfiguration configuration)
        {
            _userRepository = userRepo;
            _securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Keys:JwtKey"] ?? ""));
        }

        // Create Claims and generate Access Tokens
        public async Task<string> GenerateToken(User user)
        {
            user = await _userRepository.GetByIdAsync(user.UserId);
            List<Claim> claims = [
                new("Id", user.UserId.ToString()),
                new(ClaimTypes.NameIdentifier, user.UserName),
                new(ClaimTypes.Role, user.Role)
            ];

            var credential = new SigningCredentials(_securityKey, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(2),
                SigningCredentials = credential
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        // Generate refresh Tokens
        public string GenerateRefreshToken(User user)
        {
            return Guid.NewGuid().ToString();
        }

        // Checks if user's access token is invalidated during request
        public bool IsLoggedOut(string token)
        {
            if (_logoutList.TryGetValue(token, out var expiry))
            {
                if (DateTime.UtcNow < expiry)
                    return true;
                _logoutList.TryRemove(token, out _);
            }
            return false;
        }

        // Invalidates user's current access token
        public void LogoutToken(string token, DateTime expiry)
        {
            if (!string.IsNullOrEmpty(token))
                _logoutList[token] = expiry;
        }
    }
}