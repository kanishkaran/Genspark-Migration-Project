using E_CommerceAPI.DTOs.Order;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace E_CommerceAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<int, Order> _orderRepository;

        public OrderService(IRepository<int, Order> orderRepo)
        {
            _orderRepository = orderRepo;
        }

        public async Task<ICollection<Order>> GetAllOrders(int page, int pageSize)
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }

        public async Task<Order> GetOrderById(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Order with Id: {id} was not found");
            return order;
        }

        public async Task<Order> AddOrder(OrderAddRequestDto dto)
        {
            var order = new Order
            {
                OrderName = dto.OrderName,
                OrderDate = DateTime.UtcNow,
                PaymentType = "Cash",
                Status = "Processing",
                CustomerName = dto.CustomerName,
                CustomerPhone = dto.CustomerPhone,
                CustomerEmail = dto.CustomerEmail,
                CustomerAddress = dto.CustomerAddress
            };
            return await _orderRepository.AddAsync(order);
        }

        public async Task<Order> UpdateOrder(int id, OrderAddRequestDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Order with Id: {id} was not found");

            order.OrderName = dto.OrderName;

            order.CustomerName = dto.CustomerName;
            order.CustomerPhone = dto.CustomerPhone;
            order.CustomerEmail = dto.CustomerEmail;
            order.CustomerAddress = dto.CustomerAddress;

            return await _orderRepository.UpdateAsync(id, order);
        }

        public async Task DeleteOrder(int id)
        {
            await _orderRepository.DeleteAsync(id);
        }

        public async Task<byte[]> exportPdf()
        {
            var orders = await _orderRepository.GetAllAsync();
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(12));
                    page.PageColor(Colors.White);

                    page.Header()
                        .Text("Order Listing Report")
                        .SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40); // ID
                                columns.RelativeColumn();   // Name
                                columns.RelativeColumn();   // Phone
                                columns.RelativeColumn();   // Email
                                columns.RelativeColumn();   // Payment
                                columns.RelativeColumn();   // Status
                                columns.RelativeColumn();   // Date
                            });

                            // Table Header
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("ID").Bold();
                                header.Cell().Element(CellStyle).Text("Customer").Bold();
                                header.Cell().Element(CellStyle).Text("Phone").Bold();
                                header.Cell().Element(CellStyle).Text("Email").Bold();
                                header.Cell().Element(CellStyle).Text("Payment").Bold();
                                header.Cell().Element(CellStyle).Text("Status").Bold();
                                header.Cell().Element(CellStyle).Text("Date").Bold();
                            });

                            // Table Rows
                            foreach (var order in orders)
                            {
                                table.Cell().Element(CellStyle).Text(order.OrderId.ToString());
                                table.Cell().Element(CellStyle).Text(order.CustomerName);
                                table.Cell().Element(CellStyle).Text(order.CustomerPhone);
                                table.Cell().Element(CellStyle).Text(order.CustomerEmail);
                                table.Cell().Element(CellStyle).Text(order.PaymentType);
                                table.Cell().Element(CellStyle).Text(order.Status);
                                table.Cell().Element(CellStyle).Text(order.OrderDate.ToString());
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Generated on {DateTime.Now:dd MMM yyyy HH:mm}");
                });
            }).GeneratePdf();

            static IContainer CellStyle(IContainer container)
            {
                return container
                    .BorderBottom(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .PaddingVertical(4)
                    .PaddingHorizontal(2);
            }
        }

    }
}