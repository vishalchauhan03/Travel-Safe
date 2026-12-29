using Microsoft.AspNetCore.Mvc;
using TravelApprovalSystem.DTOs;
using TravelApprovalSystem.Services;

namespace TravelApprovalSystem.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _service;

        public AuthController(AuthService service)
        {
            _service = service;
        }


        // User login
        [HttpPost("login")]
        public IActionResult Login(LoginRequestDto dto)
        {
            var result = _service.Login(dto);

            if (result == null)
                return BadRequest("Invalid Credentials");

            return Ok(result);
        }

        // User logout
        [HttpPost("logout/{userId}")]
        public IActionResult Logout(int userId)
        {
            var result = _service.Logout(userId);

            return Ok(new
            {
                message = result
            });
        }
    }
}