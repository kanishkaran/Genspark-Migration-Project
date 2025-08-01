using E_CommerceAPI.DTOs.Order;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface IOrderService
    {
        Task<ICollection<Order>> GetAllOrders(int page, int pageSize);
        Task<Order> GetOrderById(int id);
        Task<Order> AddOrder(OrderAddRequestDto dto);
        Task<Order> UpdateOrder(int id, OrderAddRequestDto dto);
        Task DeleteOrder(int id);
        Task<byte[]> exportPdf();
    }
}