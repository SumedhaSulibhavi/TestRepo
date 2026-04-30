using Microsoft.AspNetCore.Mvc;
using GroceryAppWebAPI.Helpers;

namespace GroceryAppWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(string username)
        {
            // Simple admin check
            if (username != "admin")
            {
                return Unauthorized("Only admin can login");
            }

            var token = _jwtService.GenerateToken(username);
            return Ok(new { token });
        }
    }
}
