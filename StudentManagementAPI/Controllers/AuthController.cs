using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Authentication;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto loginDto)
        {
            // Hardcoded user for assessment
            if (loginDto.Username == "admin" &&
                loginDto.Password == "password123")
            {
                var token = _jwtService.GenerateToken(loginDto.Username);

                return Ok(new
                {
                    Token = token
                });
            }

            return Unauthorized(new
            {
                Message = "Invalid username or password."
            });
        }
    }
}