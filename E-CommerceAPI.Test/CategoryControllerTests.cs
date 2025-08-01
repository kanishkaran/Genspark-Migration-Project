using E_CommerceAPI.Controllers;
using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.Category;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace E_CommerceAPI.Test
{
    [TestFixture]
    public class CategoryControllerTests
    {
        private Mock<ICategoryService> _categoryServiceMock;
        private CategoryController _controller;

        [SetUp]
        public void Setup()
        {
            _categoryServiceMock = new Mock<ICategoryService>();
            _controller = new CategoryController(_categoryServiceMock.Object);
        }

        [Test]
        public async Task GetAll_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            var expected = new[] { new Category { CategoryId = 1, Name = "Test" } };
            _categoryServiceMock.Setup(s => s.GetAllCategory(dto.Page, dto.Pagesize)).ReturnsAsync(expected);

            var result = await _controller.GetAll(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task GetAll_ReturnsNotFound_OnException()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            _categoryServiceMock.Setup(s => s.GetAllCategory(dto.Page, dto.Pagesize)).ThrowsAsync(new Exception("fail"));

            var result = await _controller.GetAll(dto);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
            Assert.That(((NotFoundObjectResult)result).Value, Is.EqualTo("fail"));
        }

        [Test]
        public async Task GetById_ReturnsOk_WhenServiceSucceeds()
        {
            var expected = new Category { CategoryId = 1, Name = "Test" };
            _categoryServiceMock.Setup(s => s.GetCategoryById(1)).ReturnsAsync(expected);

            var result = await _controller.GetById(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task AddCategory_ReturnsCreated_WhenServiceSucceeds()
        {
            var dto = new CategoryAddRequestDto { CategoryName = "NewCat" };
            var expected = new Category { CategoryId = 1, Name = "Test" };
            _categoryServiceMock.Setup(s => s.AddCategory(dto)).ReturnsAsync(expected);

            var result = await _controller.AddCategory(dto);

            Assert.That(result, Is.InstanceOf<CreatedResult>());
            Assert.That(((CreatedResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task DeleteCategory_ReturnsNoContent_WhenServiceSucceeds()
        {
            _categoryServiceMock.Setup(s => s.DeleteCategory(1)).Returns(Task.CompletedTask);

            var result = await _controller.DeleteCategory(1);

            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }
    }
}