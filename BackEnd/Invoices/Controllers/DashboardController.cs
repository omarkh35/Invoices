using Microsoft.AspNetCore.Mvc;
using BLL.DTOs;
using BLL.Interfaces;
using BLL.Services;

namespace Invoices.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats([FromQuery] int year, [FromQuery] int month)
        {
            var result = await _dashboardService.GetMonthlyStatsAsync(year, month);
            return Ok(result);
        }
    }
}
