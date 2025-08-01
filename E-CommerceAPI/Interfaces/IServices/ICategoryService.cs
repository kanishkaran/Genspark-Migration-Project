using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.Category;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface ICategoryService
    {
        Task<Category> GetCategoryById(int id);
        Task<ICollection<Category>> GetAllCategory(int page, int pageSize);
        Task<Category> AddCategory(CategoryAddRequestDto category);
        Task DeleteCategory(int id);
    }
}