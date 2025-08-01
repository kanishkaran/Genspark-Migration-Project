using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class UserRepository(AppDbContext context) : Repository<int, User>(context)
    {
        public override async Task<IEnumerable<User>> GetAllAsync()
        {
            var users = await _context.Users.OrderByDescending(u => u.UserId).ToListAsync() ??
                                        throw new Exception("No User found in the database");
            return users;
        }

        public override async Task<User> GetByIdAsync(int id)
        {
            var user = await _context.Users.SingleOrDefaultAsync(user => user.UserId == id);
            return user!;
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            var user = await _context.Users.SingleOrDefaultAsync(user => user.UserName == username);
            return user!;
        }
    }
}