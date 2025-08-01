using E_CommerceAPI.DTOs.Category;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<int, Category> _categoryRepository;

        public CategoryService(IRepository<int, Category> categoryRepo)
        {
            _categoryRepository = categoryRepo;
        }
        public async Task<Category> AddCategory(CategoryAddRequestDto category)
        {
            if (category.CategoryName.Length ==  0)
            {
                throw new ArgumentNullException(category.CategoryName);
            }
            var categories = await _categoryRepository.GetAllAsync();

            if (categories != null && categories.Any(c => c.Name.Equals(category.CategoryName, StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new Exception($"The Category with name: {category.CategoryName} already exists");
            }

            var newCategory = new Category
            {
                Name = category.CategoryName
            };

            return await _categoryRepository.AddAsync(newCategory);

        }


        public async Task<ICollection<Category>> GetAllCategory(int page, int pageSize)
        {
            var categories = await _categoryRepository.GetAllAsync();
            if (!categories.Any())
                throw new Exception("There are no categories in the database");

            var paginated = categories.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return paginated;
        }

        public async Task<Category> GetCategoryById(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id) ??
                                throw new KeyNotFoundException($"There is no Category with Id {id}");
            return category;
        }
        public async Task DeleteCategory(int id)
        {
            await _categoryRepository.DeleteAsync(id);
        }
    }
}