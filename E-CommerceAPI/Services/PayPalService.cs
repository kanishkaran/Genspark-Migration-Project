using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using E_CommerceAPI.DTOs;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.models;
using Microsoft.Extensions.Options;

namespace E_CommerceAPI.Services
{
    public class PayPalService
    {
        private readonly HttpClient _httpClient;
        private readonly PaypalSettings _settings;
        private readonly IRepository<int, Product> _productRepo;

        public PayPalService(HttpClient httpClient, IOptions<PaypalSettings> settings, IRepository<int, Product> productRepo)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _productRepo = productRepo;
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var byteArray = Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.Secret}");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            var requestBody = new StringContent("grant_type=client_credentials", Encoding.UTF8, "application/x-www-form-urlencoded");
            var response = await _httpClient.PostAsync($"{_settings.BaseUrl}/v1/oauth2/token", requestBody);
            var json = await response.Content.ReadAsStringAsync();

            return JsonDocument.Parse(json).RootElement.GetProperty("access_token").GetString()!;
        }

        public async Task<string> CreateOrder(List<Cart> cartItems, string currency = "USD")
        {
            var accessToken = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var productIds = cartItems.Select(c => c.ProductId).ToList();
            var allProducts = await _productRepo.GetAllAsync();
            var products = allProducts
                .Where(p => productIds.Contains(p.ProductId))
                .ToList();

            var items = new List<object>();
            double? total = 0;

            foreach (var cart in cartItems)
            {
                var product = products.FirstOrDefault(p => p.ProductId == cart.ProductId);
                if (product == null) continue;

                var lineTotal = product.Price * cart.Quantity;
                total += lineTotal;

                items.Add(new
                {
                    name = product.ProductName,
                    quantity = cart.Quantity.ToString(),
                    unit_amount = new
                    {
                        currency_code = currency,
                        value = product.Price.ToString()
                    }
                });
            }

            var order = new
            {
                intent = "CAPTURE",
                application_context = new
                {
                    return_url = "http://localhost:4200/home/payment-success",
                    cancel_url = "http://localhost:4200/home/payment-cancel"
                },
                purchase_units = new[]
                {
            new
            {
                amount = new
                {
                    currency_code = currency,
                    value = total.ToString(),
                    breakdown = new
                    {
                        item_total = new
                        {
                            currency_code = currency,
                            value = total.ToString()
                        }
                    }
                },
                 items
            }
        }
            };

            var content = new StringContent(JsonSerializer.Serialize(order), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_settings.BaseUrl}/v2/checkout/orders", content);
            return await response.Content.ReadAsStringAsync();
        }


        public async Task<string> CaptureOrder(string orderId)
        {
            var accessToken = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var content = new StringContent("{}", Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                $"{_settings.BaseUrl}/v2/checkout/orders/{orderId}/capture",
                content
            );

            return await response.Content.ReadAsStringAsync();
        }

    }
}