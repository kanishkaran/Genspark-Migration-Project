using E_CommerceAPI.DTOs.ShoppingCart;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface IShoppingCartService
    {
        Task<string> CheckoutOrder(int id, OrderCheckoutDto dto);
    }
}