using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DashboardDTOs;
using Utility.Services.IService;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("tourist")]
        //[Authorize(Roles = "Tourist")]
        public async Task<ActionResult<TouristDashboardDto>> GetTouristDashboard()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { Errors = new[] { "User not authenticated" } });

                var dashboard = await _dashboardService.GetTouristDashboardAsync(userId);
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("hotel")]
        //[Authorize(Roles = "Hotel")]
        public async Task<ActionResult<HotelDashboardDto>> GetHotelDashboard()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { Errors = new[] { "User not authenticated" } });

                var dashboard = await _dashboardService.GetHotelDashboardAsync(userId);
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("tourismcompany")]
        //[Authorize(Roles = "TourismCompany")]
        public async Task<ActionResult<TourismCompanyDashboardDto>> GetTourismCompanyDashboard()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { Errors = new[] { "User not authenticated" } });

                var dashboard = await _dashboardService.GetTourismCompanyDashboardAsync(userId);
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("tourguide")]
        [Authorize(Roles = "TourGuide")]
        public async Task<ActionResult<TourGuideDashboardDto>> GetTourGuideDashboard()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { Errors = new[] { "User not authenticated" } });

                var dashboard = await _dashboardService.GetTourGuideDashboardAsync(userId);
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AdminDashboardDto>> GetAdminDashboard()
        {
            try
            {
                var dashboard = await _dashboardService.GetAdminDashboardAsync();
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpPut("profile")]
        [Authorize(Roles = "Tourist,Hotel,TourismCompany,TourGuide")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { Errors = new[] { "User not authenticated" } });

                await _dashboardService.UpdateProfileAsync(userId, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }
    }
}

