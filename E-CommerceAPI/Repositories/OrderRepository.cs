using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class OrderRepository(AppDbContext context) : Repository<int, Order>(context)
    {
        public override async Task<IEnumerable<Order>> GetAllAsync()
        {
            var allOrders = await _context.Orders.Include(o => o.OrderDetails)
                                                 .OrderByDescending(o => o.OrderId)
                                                 .ToListAsync();
            return allOrders;
        }

        public override async Task<Order> GetByIdAsync(int id)
        {
            var order = await _context.Orders.SingleOrDefaultAsync(o => o.OrderId == id) ??
                                        throw new KeyNotFoundException($"Order with Id: {id} was not found");
            return order;
        }
    }
}