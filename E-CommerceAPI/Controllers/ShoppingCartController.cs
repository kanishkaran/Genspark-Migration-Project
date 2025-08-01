using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.ShoppingCart;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]
    public class ShoppingCartController : ControllerBase
    {
        private readonly IShoppingCartService _cartService;
        private readonly IOrderService _orderService;
        private readonly PayPalService _paypal;

        public ShoppingCartController(IShoppingCartService shoppingCartService,
                                      PayPalService payPalService,
                                      IOrderService orderService)
        {
            _cartService = shoppingCartService;
            _orderService = orderService;
            _paypal = payPalService;
        }


        [HttpPost]
        public async Task<IActionResult> ProcessOrder([FromBody] OrderCheckoutDto dto)
        {
            try
            {
                var order = await _orderService.AddOrder(dto.Order!);

                var orderDetail = await _cartService.CheckoutOrder(order.OrderId, dto);
                return Ok(orderDetail);
            }
            catch
            {
                return BadRequest();
            }
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] List<Cart> cart)
        {
            var result = await _paypal.CreateOrder(cart);
            return Content(result, "application/json");
        }

        [HttpPost("capture-order/{orderId}")]
        public async Task<IActionResult> CaptureOrder(string orderId)
        {
            var result = await _paypal.CaptureOrder(orderId);
            return Content(result, "application/json");
        }
    }
}