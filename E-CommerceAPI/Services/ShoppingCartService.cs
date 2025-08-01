using E_CommerceAPI.DTOs.ShoppingCart;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using E_CommerceAPI.Repositories;

namespace E_CommerceAPI.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IRepository<int, Order> _orderRepo;
        private readonly IRepository<int, Product> _productRepo;
        private readonly OrderDetailRepository _orderDetailRepo;

        public ShoppingCartService(IRepository<int, Order> orderRepo,
                                   IRepository<int, Product> productRepo,
                                   OrderDetailRepository orderDetailRepository)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _orderDetailRepo = orderDetailRepository;
        }
        public async Task<string> CheckoutOrder(int id, OrderCheckoutDto dto)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            foreach (var item in dto.Carts)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                var orderDetail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = product.ProductId,
                    Price = product.Price,
                    Quantity = item.Quantity
                };

                await _orderDetailRepo.AddAsync(orderDetail);
            }

            return "Order Placed Successfully";
        }
    }
}