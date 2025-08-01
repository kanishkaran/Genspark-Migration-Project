using E_CommerceAPI.Controllers;
using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.Colors;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace E_CommerceAPI.Test
{
    [TestFixture]
    public class ColorControllerTests
    {
        private Mock<IColorService> _colorServiceMock;
        private ColorController _controller;

        [SetUp]
        public void Setup()
        {
            _colorServiceMock = new Mock<IColorService>();
            _controller = new ColorController(_colorServiceMock.Object);
        }

        [Test]
        public async Task GetAllColors_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            var expected = new[] { new Color { ColorId = 1, Name = "Red" } };
            _colorServiceMock.Setup(s => s.GetAllColors(dto.Page, dto.Pagesize)).ReturnsAsync(expected);

            var result = await _controller.GetAllColors(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task GetAllColors_ReturnsNotFound_OnException()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            _colorServiceMock.Setup(s => s.GetAllColors(dto.Page, dto.Pagesize)).ThrowsAsync(new Exception("fail"));

            var result = await _controller.GetAllColors(dto);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
            Assert.That(((NotFoundObjectResult)result).Value, Is.EqualTo("fail"));
        }

        [Test]
        public async Task GetById_ReturnsOk_WhenServiceSucceeds()
        {
            var expected = new Color { ColorId = 1, Name = "Red" };
            _colorServiceMock.Setup(s => s.GetColorById(1)).ReturnsAsync(expected);

            var result = await _controller.GetById(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task AddColor_ReturnsCreated_WhenServiceSucceeds()
        {
            var dto = new ColorAddRequestDto { ColorName = "Blue" };
            var expected = new Color { ColorId = 1, Name = "Blue" };
            _colorServiceMock.Setup(s => s.AddColor(dto)).ReturnsAsync(expected);

            var result = await _controller.AddColor(dto);

            Assert.That(result, Is.InstanceOf<CreatedResult>());
            Assert.That(((CreatedResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task DeleteColor_ReturnsNoContent_WhenServiceSucceeds()
        {
            _colorServiceMock.Setup(s => s.DeleteColor(1)).Returns(Task.CompletedTask);

            var result = await _controller.DeleteColor(1);

            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }
    }
}