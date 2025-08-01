
using System.ComponentModel.DataAnnotations;

namespace E_CommerceAPI.DTOs.Auth
{
    public class UserLoginRequestDto
    {
        [MinLength(3)]
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}