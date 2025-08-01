namespace E_CommerceAPI.DTOs
{
    public class CaptchaResponse
    {
        public bool Success { get; set; }
        public string[] ErrorCodes { get; set; } = [];
    }
}