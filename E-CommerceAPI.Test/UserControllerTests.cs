using E_CommerceAPI.Controllers;
using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.User;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace E_CommerceAPI.Test
{
    [TestFixture]
    public class UserControllerTests
    {
        private Mock<IUserService> _userServiceMock;
        private UserController _controller;

        [SetUp]
        public void Setup()
        {
            _userServiceMock = new Mock<IUserService>();
            _controller = new UserController(_userServiceMock.Object);
        }

        [Test]
        public async Task GetAllUsers_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new PaginatedRequestDto { Page = 1, Pagesize = 10 };
            var expected = new List<User> { new User { UserId = 1, UserName = "TestUser" } };
            _userServiceMock.Setup(s => s.GetAllUsers(dto.Page, dto.Pagesize)).ReturnsAsync(expected);

            var result = await _controller.GetAllUsers(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task GetUserById_ReturnsOk_WhenServiceSucceeds()
        {
            var expected = new User { UserId = 1, UserName = "TestUser" };
            _userServiceMock.Setup(s => s.GetUserById(1)).ReturnsAsync(expected);

            var result = await _controller.GetUserById(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task CreateUser_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new UserCreateRequestDto { UserName = "NewUser", Password = "pass", Role = "user" };
            var expected = new User { UserId = 2, UserName = "NewUser" };
            _userServiceMock.Setup(s => s.CreateUser(dto)).ReturnsAsync(expected);

            var result = await _controller.CreateUser(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }

        [Test]
        public async Task UpdateUserRole_ReturnsOk_WhenServiceSucceeds()
        {
            var dto = new UserUpdateRequestDto { RoleName = "user" };
            var expected = new User { UserId = 1, UserName = "TestUser", Role = "user" };
            _userServiceMock.Setup(s => s.UpdateUser(1, dto)).ReturnsAsync(expected);

            var result = await _controller.UpdateUserRole(1, dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expected));
        }
    }
}