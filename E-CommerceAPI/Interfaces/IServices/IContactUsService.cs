using E_CommerceAPI.DTOs.ContactUs;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface IContactUsService
    {
        Task<ICollection<ContactUs>> GetAllContactUs(int page, int pageSize);
        Task<ContactUs> GetById(int id);
        Task<ContactUsAddResponseDto> AddContactUsContent(ContactUsAddRequestDto dto);
        Task DeleteContactUs(int id);
    }
}