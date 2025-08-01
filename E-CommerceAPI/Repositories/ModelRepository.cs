using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class ModelRepository : Repository<int, Model>
    {
        public ModelRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Model>> GetAllAsync()
        {
            var models = await _context.Models.OrderBy(m => m.Name).ToListAsync();
            return models;
        }

        public override async Task<Model> GetByIdAsync(int id)
        {
            var model = await _context.Models.SingleOrDefaultAsync(model => model.ModelId == id) ??
                                    throw new KeyNotFoundException($"Model with Id: {id} was not found");
            return model;
        }
    }
}