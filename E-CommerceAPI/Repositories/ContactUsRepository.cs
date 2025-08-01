using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class ContactUsRepository(AppDbContext context) : Repository<int, ContactUs>(context)
    {
        public override async Task<IEnumerable<ContactUs>> GetAllAsync()
        {
            var entries = await _context.ContactUs.OrderBy(c => c.Name).ToListAsync();
            return entries;
        }

        public override async Task<ContactUs> GetByIdAsync(int id)
        {
            var entry = await _context.ContactUs.SingleOrDefaultAsync(c => c.Id == id) ??
                                    throw new KeyNotFoundException($"Contact-us entry with Id: {id} was not found");
            return entry;
        }
    }
}