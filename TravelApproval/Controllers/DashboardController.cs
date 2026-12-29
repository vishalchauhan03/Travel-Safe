using Microsoft.AspNetCore.Mvc;
using TravelApprovalSystem.Services;

namespace TravelApprovalSystem.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _service;

        public DashboardController(DashboardService service)
        {
            _service = service;
        }


        // Get dashboard summary counts
        [HttpGet("summary")]
        public IActionResult Summary()
        {
            return Ok(_service.GetSummary());
        }
    }
}