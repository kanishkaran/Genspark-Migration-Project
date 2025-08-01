using System.ComponentModel.DataAnnotations;


namespace E_CommerceAPI.models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? RefreshToken { get; set; } = string.Empty;
        public DateTime? RefreshTokenExpiry { get; set; }
        public ICollection<News>? News { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}