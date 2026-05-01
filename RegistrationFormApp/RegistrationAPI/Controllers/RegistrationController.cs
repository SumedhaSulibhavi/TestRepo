using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Registration.Model;
using Registration.Service;

namespace Registration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly RegistrationService _service;
        private readonly IConfiguration _config;

        public RegistrationController(RegistrationService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        // Register User
        [HttpPost("register")]
        public IActionResult Register(UserModel user)
        {
            _service.AddUser(user);
            return Ok("User registered successfully");
        }

        //  Save Login Info
        [HttpPost("login")]
        public IActionResult Login(LoginModel login)
        {
            try
            {
                _service.AddLogin(login);
                return Ok("Login data saved successfully");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //  Validate + Generate JWT Token
        [HttpPost("validate")]
        public IActionResult Validate(LoginModel login)
        {
            var result = _service.ValidateLogin(login.Email, login.PasswordHash);

            if (result == null)
                return Unauthorized("Invalid credentials");

            var token = _service.GenerateJwtToken(result, _config);

            return Ok(new
            {
                Token = token
            });
        }

        //  Protected APIs (Require Token)

        [Authorize]
        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            var users = _service.GetAllUsers();
            return Ok(users);
        }

        [Authorize]
        [HttpGet("user/{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = _service.GetUserById(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }
        [Authorize]
        [HttpPut("update")]
        public IActionResult UpdateUser([FromBody] UserModel user)
        {
            if (user == null || user.Id <= 0)
            {
                return BadRequest("Invalid user data");
            }

            try
            {
                _service.UpdateUser(user);
                return Ok("User updated successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteUser(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            try
            {
                _service.DeleteUser(id);
                return Ok("User deleted successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}



//{
//    "firstName": "Sumedha",
//  "lastName": "S",
//  "role": "User",
//  "phoneNumber": "9876543210"
//}
//http://localhost:5032/api/registration/register

//{
//    "userId": 1,
//  "email": "sumedha@gmail.com",
//  "passwordHash": "123456"
//}

//{
//    "email": "sumedha@gmail.com",
//  "passwordHash": "123456"
//}