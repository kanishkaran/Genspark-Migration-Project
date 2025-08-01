using E_CommerceAPI.Controllers;
using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.Order;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace E_CommerceAPI.Test
{
    [TestFixture]
    public class OrderControllerTests
    {
        private Mock<IOrderService> _orderServiceMock;
        private OrderController _controller;

        [SetUp]
        public void Setup()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _controller = new OrderController(_orderServiceMock.Object);
        }

        [Test]
        public async Task GetAll_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            var expected = new List<Order> { new Order { OrderId = 1, OrderName = "TestOrder" } };
            _orderServiceMock.Setup(s => s.GetAllOrders(dto.Page, dto.Pagesize)).ReturnsAsync(expected);

            var result = await _controller.GetAll(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task GetById_ReturnsOk_WhenServiceSucceeds()
        {
            var expected = new Order { OrderId = 1, OrderName = "TestOrder" };
            _orderServiceMock.Setup(s => s.GetOrderById(1)).ReturnsAsync(expected);

            var result = await _controller.GetById(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task AddOrder_ReturnsCreated_WhenServiceSucceeds()
        {
            var dto = new OrderAddRequestDto { OrderName = "NewOrder" };
            var expected = new Order { OrderId = 2, OrderName = "NewOrder" };
            _orderServiceMock.Setup(s => s.AddOrder(dto)).ReturnsAsync(expected);

            var result = await _controller.AddOrder(dto);

            Assert.That(result, Is.InstanceOf<CreatedResult>());
            Assert.That(((CreatedResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task DeleteOrder_ReturnsNoContent_WhenServiceSucceeds()
        {
            _orderServiceMock.Setup(s => s.DeleteOrder(1)).Returns(Task.CompletedTask);

            var result = await _controller.DeleteOrder(1);

            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }
    }
}