using Microsoft.AspNetCore.Mvc;

namespace StudentmanagementWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CrudOperationController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok("Crud Controller Working");
        }
    }
}