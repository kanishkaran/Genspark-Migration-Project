using E_CommerceAPI.DTOs.Colors;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface IColorService
    {
        Task<ICollection<Color>> GetAllColors(int page, int pageSize);
        Task<Color> GetColorById(int id);
        Task<Color> AddColor(ColorAddRequestDto dto);
        Task DeleteColor(int id);
    }
}