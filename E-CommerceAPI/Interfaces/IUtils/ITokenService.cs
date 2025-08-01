using E_CommerceAPI.models;

namespace E_CommerceAPI.Interfaces.IUtils
{
    public interface ITokenService
    {
        Task<string> GenerateToken(User user);
        string GenerateRefreshToken(User user);
        void LogoutToken(string token, DateTime expiry);
        bool IsLoggedOut(string token);
    }
}