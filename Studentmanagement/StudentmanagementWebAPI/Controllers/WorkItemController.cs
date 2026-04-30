using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementWebAPI.Model;

namespace StudentManagementWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WorkItemController : ControllerBase
    {
        public readonly WorkItemDbContext workItemDBContext;

        public WorkItemController(WorkItemDbContext _context)
        {
            workItemDBContext = _context;
        }

        [HttpGet("WorkItem")]
        public IActionResult GetWorkItems()
        {
            return Ok(workItemDBContext.WorkItems.ToList());
        }

        [HttpGet("OrderByDesc")]
        public IActionResult SortedDescending()
        {
            var sortedDesc = workItemDBContext.WorkItems
                                .OrderByDescending(w => w.Priority)
                                .ToList();

            return Ok(sortedDesc);
        }
    }
}
