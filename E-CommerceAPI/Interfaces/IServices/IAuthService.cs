using E_CommerceAPI.DTOs.Auth;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<UserLoginResponseDto> LoginUser(UserLoginRequestDto loginRequest);
        Task<string> Logout(string username, string accessToken);
        Task<UserLoginResponseDto> RefreshToken(string username, string refreshToken);
    }
}