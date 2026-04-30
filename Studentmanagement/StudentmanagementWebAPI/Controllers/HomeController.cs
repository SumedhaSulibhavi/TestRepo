using Microsoft.AspNetCore.Mvc;

namespace StudentmanagementWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    
    public class HomeController : ControllerBase
    {
        [HttpGet("first")]
        public IActionResult GetFirst()
        {
            return Ok("Web API created");
        }

        [HttpPost("second")]
        public IActionResult GetSecond()
        {
            string[] courses = new string[]
                {
        "CSE",
        "ECE",
        "Mech",
        "Civil"
                };

            return Ok(courses);
        }

        [HttpPut("third")]
        public IActionResult GetThird()
        {
            string[] courses = new string[]
            {
                "EEE",
                "AIML"
            };
            return Ok(courses);
        }

        [HttpDelete("fourth")]
        public IActionResult GetFourth(string course)
        {
            return Ok($"Course deleted: {course}");
        }
    }

   
}
