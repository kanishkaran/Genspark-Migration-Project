using System.Security.Claims;
using E_CommerceAPI.Controllers;
using E_CommerceAPI.DTOs.Auth;
using E_CommerceAPI.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace E_CommerceAPI.Test
{
    [TestFixture]
    public class AuthControllerTests
    {
        private Mock<IAuthService> _authServiceMock;
        private AuthController _controller;

        [SetUp]
        public void Setup()
        {
            _authServiceMock = new Mock<IAuthService>();
            _controller = new AuthController(_authServiceMock.Object);
        }

        [Test]
        public async Task LoginUser_ReturnsOk_WhenLoginSucceeds()
        {
            var dto = new UserLoginRequestDto();
            var expectedResult = new UserLoginResponseDto { AccessToken = "abc" };
            _authServiceMock.Setup(s => s.LoginUser(dto)).ReturnsAsync(expectedResult);

            var result = await _controller.LoginUser(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expectedResult));
        }

        [Test]
        public async Task LoginUser_ReturnsBadRequest_OnException()
        {
            var dto = new UserLoginRequestDto();
            _authServiceMock.Setup(s => s.LoginUser(dto)).ThrowsAsync(new Exception("fail"));

            var result = await _controller.LoginUser(dto);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(((BadRequestObjectResult)result).Value, Is.EqualTo("fail"));
        }

        [Test]
        public async Task RefreshToken_ReturnsOk_WhenRefreshSucceeds()
        {
            var dto = new RefreshTokenDto { Username = "user", RefreshToken = "token" };
            var expectedResponse = new UserLoginResponseDto { AccessToken = "newtoken" };
            _authServiceMock.Setup(s => s.RefreshToken(dto.Username, dto.RefreshToken)).ReturnsAsync(expectedResponse);

            var result = await _controller.RefreshToken(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value, Is.EqualTo(expectedResponse));
        }

        [Test]
        public async Task LogoutUser_ReturnsOk_WhenLogoutSucceeds()
        {
            var httpContext = new DefaultHttpContext();
            httpContext.Items["access_token"] = "token";
            var claims = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "user")]);
            var claimsPrincipal = new ClaimsPrincipal(claims);

            _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            _controller.ControllerContext.HttpContext.User = claimsPrincipal;

            _authServiceMock.Setup(s => s.Logout("user", "token")).ReturnsAsync("Logged out");

            var result = await _controller.LogoutUser();

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(((OkObjectResult)result).Value!.GetType().GetProperty("message")?.GetValue(((OkObjectResult)result).Value), Is.EqualTo("Logged out"));
        }
    }
}