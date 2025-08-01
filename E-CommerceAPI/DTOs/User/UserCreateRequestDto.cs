
namespace E_CommerceAPI.DTOs.User
{
    public class UserCreateRequestDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsAdmin { get; set; } = false;
        public string? AdminSecret { get; set; }
    }
}