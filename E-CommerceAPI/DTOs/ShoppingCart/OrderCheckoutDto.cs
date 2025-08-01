using E_CommerceAPI.DTOs.Order;

namespace E_CommerceAPI.DTOs.ShoppingCart
{
    public class OrderCheckoutDto
    {
        public OrderAddRequestDto? Order { get; set; }
        public List<Cart> Carts { get; set; } = [];
    }
}