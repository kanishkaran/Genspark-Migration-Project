using E_CommerceAPI.DTOs.Models;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface IModelService
    {
        Task<Model> GetModelById(int id);
        Task<ICollection<Model>> GetAllModels(int page, int pageSize);
        Task<Model> AddModel(ModelAddRequestDto Model);
        Task DeleteModel(int id);
    }
}