//using Microsoft.AspNetCore.Mvc;
//using GroceryApp.Service;
//using Microsoft.AspNetCore.Authorization;


//namespace GroceryAppWebAPI.Controllers
//{
//    [ApiController]
//    [Route("[controller]")]
//    [Authorize]
//    public class GroceryController : ControllerBase
//    {
//        public GroceryService _groceryService;

//        public GroceryController(GroceryService groceryService)
//        {
//            _groceryService = groceryService;
//        }

//        [HttpGet("User")]
//        public IActionResult GetByUser(int userId)
//        {
//            var data = _groceryService.GetGroceriesByUser(userId);
//            return Ok(data);
//        }

//        [HttpGet("next15days")]
//        public IActionResult GetNext15Days()
//        {
//            var data = _groceryService.GetNext15DaysGroceries();
//            return Ok(data);
//        }
//    }
//}


using Microsoft.AspNetCore.Mvc;
using GroceryApp.Service;
using Microsoft.AspNetCore.Authorization;

namespace GroceryAppWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]// 🔐 Requires JWT token
    public class GroceryController : ControllerBase
    {
        private readonly GroceryService _groceryService;

        public GroceryController(GroceryService groceryService)
        {
            _groceryService = groceryService;
        }

        // ✅ GET: /Grocery/User?userId=2
        [HttpGet("User")]
        public IActionResult GetByUser([FromQuery] int userId)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid userId");
            }

            var data = _groceryService.GetGroceriesByUser(userId);

            if (data == null || !data.Any())
            {
                return NotFound("No groceries found for this user");
            }

            return Ok(data);
        }

        // ✅ GET: /Grocery/next15days
        [HttpGet("next15days")]
        public IActionResult GetNext15Days()
        {
            var data = _groceryService.GetNext15DaysGroceries();

            if (data == null || !data.Any())
            {
                return NotFound("No upcoming groceries found");
            }

            return Ok(data);
        }
    }
}

//http://localhost:5023/Auth/login?username=admin
//http://localhost:5023/Grocery/User?userId=2
//http://localhost:5023/Grocery/next15days