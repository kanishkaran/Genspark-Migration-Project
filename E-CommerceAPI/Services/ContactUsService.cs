using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.ContactUs;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Services
{
    public class ContactUsService : IContactUsService
    {
        private readonly IRepository<int, ContactUs> _contactUsRepo;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ContactUsService(IRepository<int, ContactUs> repository,
                                HttpClient httpClient,
                                IConfiguration configuration)
        {
            _contactUsRepo = repository;
            _httpClient = httpClient;

            _configuration = configuration;
        }
        public async Task<ContactUsAddResponseDto> AddContactUsContent(ContactUsAddRequestDto dto)
        {
            var isSuccess = await ValidateCaptcha(dto.UserResponse);
            // if (!isSuccess)
            //     throw new Exception("Invalid Captcha");

            var contactUs = new ContactUs
            {
                Name = dto.Name,
                Email = dto.Email,
                Content = dto.Content,
                Phone = dto.Phone
            };

            await _contactUsRepo.AddAsync(contactUs);

            return new ContactUsAddResponseDto
            {
                Message = "Your query has been submitted successfully. We will get back you you shortly"
            };
        }

        private async Task<bool> ValidateCaptcha(string userResponse)
        {
            var reCaptchaSecretKey = _configuration["Keys:Recaptcha"];

            if (reCaptchaSecretKey != null && userResponse != null)
            {
                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    {"secret", reCaptchaSecretKey },
                    {"response", userResponse }
                });
                var response = await _httpClient.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<CaptchaResponse>();
                    return result!.Success;
                }
            }
            return false;
        }


        public async Task<ICollection<ContactUs>> GetAllContactUs(int page, int pageSize)
        {
            var allQueries = await _contactUsRepo.GetAllAsync();
            if (allQueries.Count() == 0)
                throw new Exception("No Queries Found in the database");

            var paginated = allQueries
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();
            return paginated;
        }

        public async Task<ContactUs> GetById(int id)
        {
            var query = await _contactUsRepo.GetByIdAsync(id);
            return query;
        }
        public async Task DeleteContactUs(int id)
        {
            await _contactUsRepo.DeleteAsync(id);
        }
    }
}