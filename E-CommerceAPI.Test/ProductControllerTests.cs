using E_CommerceAPI.Controllers;
using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.Products;
using E_CommerceAPI.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace E_CommerceAPI.Test
{
    [TestFixture]
    public class ProductControllerTests
    {
        private Mock<IProductService> _productServiceMock;
        private ProductController _controller;

        [SetUp]
        public void Setup()
        {
            _productServiceMock = new Mock<IProductService>();
            _controller = new ProductController(_productServiceMock.Object);
        }

        [Test]
        public async Task GetAllProducts_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            var expected = new List<ProductAddResponseDto> { new ProductAddResponseDto { ProductId = 1, ProductName = "TestProduct" } };
            _productServiceMock.Setup(s => s.GetAllProducts(dto.Page, dto.Pagesize)).ReturnsAsync(expected);

            var result = await _controller.GetAllProducts(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task GetUserById_ReturnsOk_WhenServiceSucceeds()
        {
            var expected = new ProductAddResponseDto { ProductId = 1, ProductName = "TestProduct" };
            _productServiceMock.Setup(s => s.GetProductById(1)).ReturnsAsync(expected);

            var result = await _controller.GetUserById(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task AddProduct_ReturnsCreated_WhenServiceSucceeds()
        {
            var dto = new ProductAddRequestDto { ProductName = "NewProduct" };
            var expected = new ProductAddResponseDto { ProductId = 2, ProductName = "NewProduct" };
            _productServiceMock.Setup(s => s.AddProduct(dto)).ReturnsAsync(expected);

            var result = await _controller.AddProduct(dto);

            Assert.That(result, Is.InstanceOf<CreatedResult>());
            Assert.That(((CreatedResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task DeleteProduct_ReturnsNoContent_WhenServiceSucceeds()
        {
            _productServiceMock.Setup(s => s.DeleteProduct(1)).Returns(Task.CompletedTask);

            var result = await _controller.DeleteProduct(1);

            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }
    }
}