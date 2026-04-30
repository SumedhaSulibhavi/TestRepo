using Microsoft.AspNetCore.Mvc;

namespace StudentmanagementWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class StudentInfoController : ControllerBase
    {
        
        
            [HttpGet(Name = "GetStudentInfo")]
            public IActionResult Index()
            {
                string[] name = new string[4]
                {
                "Sumedha", "Dhanya", "laxmi", "Ram"
                };

                return Ok(name);
            }

    }
}
