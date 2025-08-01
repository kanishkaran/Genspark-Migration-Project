using System.Security.Claims;
using E_CommerceAPI.DTOs.Auth;
using E_CommerceAPI.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser(UserLoginRequestDto dto)
        {
            try
            {
                var result = await _authService.LoginUser(dto);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
        {
            try
            {
                var response = await _authService.RefreshToken(dto.Username, dto.RefreshToken);
                return Ok(response);
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }


        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> LogoutUser()
        {
            try
            {
                var username = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var accessToken = HttpContext.Items["access_token"] as string;

                var result = await _authService.Logout(username!, accessToken!);
                return Ok(new { message = result });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }


    }
}