using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class CategoryRepository(AppDbContext context) : Repository<int, Category>(context)
    {
        public override async Task<IEnumerable<Category>> GetAllAsync()
        {
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync() ??
                                       [];
            return categories;
        }

        public override async Task<Category> GetByIdAsync(int id)
        {
            var category = await _context.Categories.SingleOrDefaultAsync(c => c.CategoryId == id) ??
                                        throw new KeyNotFoundException($"The Category with Id: {id} was not found");
            return category;
        }
    }
}