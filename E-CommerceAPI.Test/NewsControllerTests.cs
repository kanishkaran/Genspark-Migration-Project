using E_CommerceAPI.Controllers;
using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.News;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace E_CommerceAPI.Test
{
    [TestFixture]
    public class NewsControllerTests
    {
        private Mock<INewsService> _newsServiceMock;
        private NewsController _controller;

        [SetUp]
        public void Setup()
        {
            _newsServiceMock = new Mock<INewsService>();
            _controller = new NewsController(_newsServiceMock.Object);
        }

        [Test]
        public async Task GetAll_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            var expected = new List<News> { new News { NewsId = 1, Title = "Test" } };
            _newsServiceMock.Setup(s => s.GetAllNews(dto.Page, dto.Pagesize)).ReturnsAsync(expected);

            var result = await _controller.GetAll(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task GetAll_ReturnsNotFound_OnException()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            _newsServiceMock.Setup(s => s.GetAllNews(dto.Page, dto.Pagesize)).ThrowsAsync(new Exception("fail"));

            var result = await _controller.GetAll(dto);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
            Assert.That(((NotFoundObjectResult)result).Value, Is.EqualTo("fail"));
        }

        [Test]
        public async Task GetById_ReturnsOk_WhenServiceSucceeds()
        {
            var expected = new News { NewsId = 1, Title = "Test" };
            _newsServiceMock.Setup(s => s.GetNewsById(1)).ReturnsAsync(expected);

            var result = await _controller.GetById(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task AddNews_ReturnsCreated_WhenServiceSucceeds()
        {
            var dto = new NewsAddRequestDto { Title = "New News" };
            var expected = new News { NewsId = 2, Title = "New News" };
            _newsServiceMock.Setup(s => s.AddNews(dto)).ReturnsAsync(expected);

            var result = await _controller.AddNews(dto);

            Assert.That(result, Is.InstanceOf<CreatedResult>());
            Assert.That(((CreatedResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task UpdateNews_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new NewsUpdateRequestDto { Title = "Updated News" };
            var expected = new News { NewsId = 1, Title = "Updated News" };
            _newsServiceMock.Setup(s => s.UpdateNews(1, dto)).ReturnsAsync(expected);

            var result = await _controller.UpdateNews(1, dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task DeleteNews_ReturnsNoContent_WhenServiceSucceeds()
        {
            _newsServiceMock.Setup(s => s.DeleteNews(1)).Returns(Task.CompletedTask);

            var result = await _controller.DeleteNews(1);

            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }

    }
}