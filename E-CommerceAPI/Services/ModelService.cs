using E_CommerceAPI.DTOs.Models;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Services
{
    public class ModelService : IModelService
    {
        private readonly IRepository<int, Model> _modelRepository;

        public ModelService(IRepository<int, Model> ModelRepo)
        {
            _modelRepository = ModelRepo;
        }

        // Get all Models in a paginated format
        public async Task<ICollection<Model>> GetAllModels(int page, int pageSize)
        {
            var allModels = await _modelRepository.GetAllAsync();
            if (allModels.Count() == 0)
                throw new Exception("No Models in the database");

            var paginated = allModels.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return paginated;
        }

        // Get Model By Id
        public async Task<Model> GetModelById(int id)
        {
            var model = await _modelRepository.GetByIdAsync(id);
            return model;
        }

        // Check Existing Model and add new Model
        public async Task<Model> AddModel(ModelAddRequestDto dto)
        {
            if (dto.ModelName.Length == 0)
                throw new Exception("Provide Valid Model name");

            var allModels = await _modelRepository.GetAllAsync();

            if (allModels.Any(c => c.Name.Equals(dto.ModelName, StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new Exception($"Model with name: {dto.ModelName} already exists");
            }

            var newModel = new Model
            {
                Name = dto.ModelName
            };

            return await _modelRepository.AddAsync(newModel);

        }


        // Delete Model by Id
        public async Task DeleteModel(int id)
        {
            await _modelRepository.DeleteAsync(id);
        }
    }
}