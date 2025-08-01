using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class ColorRepository(AppDbContext context) : Repository<int, Color>(context)
    {
        public override async Task<IEnumerable<Color>> GetAllAsync()
        {
            var colors = await _context.Colors.OrderBy(o => o.Name).ToListAsync();
            return colors;
        }

        public override async Task<Color> GetByIdAsync(int id)
        {
            var color = await _context.Colors.SingleOrDefaultAsync(c => c.ColorId == id) ??
                                    throw new KeyNotFoundException($"Color with Id: {id} was not found");
            return color;
        }
    }
}