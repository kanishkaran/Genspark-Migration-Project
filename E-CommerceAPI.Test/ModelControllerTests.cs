using E_CommerceAPI.Controllers;
using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.Models;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace E_CommerceAPI.Test
{
    [TestFixture]
    public class ModelControllerTests
    {
        private Mock<IModelService> _modelServiceMock;
        private ModelController _controller;

        [SetUp]
        public void Setup()
        {
            _modelServiceMock = new Mock<IModelService>();
            _controller = new ModelController(_modelServiceMock.Object);
        }

        [Test]
        public async Task GetAllModels_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            var expected = new[] { new Model { ModelId = 1, Name = "TestModel" } };
            _modelServiceMock.Setup(s => s.GetAllModels(dto.Page, dto.Pagesize)).ReturnsAsync(expected);

            var result = await _controller.GetAllModels(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task GetAllModels_ReturnsNotFound_OnException()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            _modelServiceMock.Setup(s => s.GetAllModels(dto.Page, dto.Pagesize)).ThrowsAsync(new Exception("fail"));

            var result = await _controller.GetAllModels(dto);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
            Assert.That(((NotFoundObjectResult)result).Value, Is.EqualTo("fail"));
        }

        [Test]
        public async Task GetById_ReturnsOk_WhenServiceSucceeds()
        {
            var expected = new Model { ModelId = 1, Name = "TestModel" } ;
            _modelServiceMock.Setup(s => s.GetModelById(1)).ReturnsAsync(expected);

            var result = await _controller.GetById(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task AddModel_ReturnsCreated_WhenServiceSucceeds()
        {
            var dto = new ModelAddRequestDto { ModelName = "NewModel" };
            var expected = new Model { ModelId = 1, Name = "NewModel" };
            _modelServiceMock.Setup(s => s.AddModel(dto)).ReturnsAsync(expected);

            var result = await _controller.AddModel(dto);

            Assert.That(result, Is.InstanceOf<CreatedResult>());
            Assert.That(((CreatedResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task DeleteModel_ReturnsNoContent_WhenServiceSucceeds()
        {
            _modelServiceMock.Setup(s => s.DeleteModel(1)).Returns(Task.CompletedTask);

            var result = await _controller.DeleteModel(1);

            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }
    }
}