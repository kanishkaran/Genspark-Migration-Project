using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class ProductRepository(AppDbContext context) : Repository<int, Product>(context)
    {
        public override async Task<IEnumerable<Product>> GetAllAsync()
        {
            var products = await _context.Products.OrderByDescending(p => p.ProductId)
                                                  .Include(p => p.Category)
                                                  .Include(p => p.User)
                                                  .Include(p => p.Color)
                                                  .Include(p => p.Model)
                                                  .ToListAsync();
            return products;
        }

        public override async Task<Product> GetByIdAsync(int id)
        {
            var product = await _context.Products.Include(p => p.Category)
                                                  .Include(p => p.User)
                                                  .Include(p => p.Color)
                                                  .Include(p => p.Model)
                        .SingleOrDefaultAsync(p => p.ProductId == id) ??
                                            throw new KeyNotFoundException($"Product with Id: {id} was not found");
            return product;
        }
    }
}