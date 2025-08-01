namespace E_CommerceAPI.DTOs.ContactUs
{
    public class ContactUsAddRequestDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string UserResponse { get; set; } = string.Empty;
    }
}