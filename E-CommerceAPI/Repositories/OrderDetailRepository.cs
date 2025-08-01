using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class OrderDetailRepository(AppDbContext context) : Repository<int, OrderDetail>(context)
    {
        public override async Task<IEnumerable<OrderDetail>> GetAllAsync()
        {
            var orderDetails = await _context.OrderDetails.ToListAsync() ??
                                            throw new Exception("No Order Details found in the database");
            return orderDetails;
        }

        public override async Task<OrderDetail> GetByIdAsync(int id)
        {
            var orderDetail = await _context.OrderDetails.SingleOrDefaultAsync(o => o.OrderId == id) ??
                                            throw new KeyNotFoundException($"Order Detail with OrderId: {id} was not found");
            return orderDetail;
        }
        public async Task<OrderDetail> GetByProductIdAsync(int id)
        {
            var orderDetail = await _context.OrderDetails.SingleOrDefaultAsync(o => o.ProductId == id) ??
                                            throw new KeyNotFoundException($"Order Detail with ProductId: {id} was not found");
            return orderDetail;
        }
    }
}