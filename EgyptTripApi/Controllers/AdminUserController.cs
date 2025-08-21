using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Models.Entities;
using Utility.Helpers;
using Utility.Services.IService;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]

    public class AdminUserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDashboardService _dashboardService;
        private readonly IEmailSender _emailSender;
        public AdminUserController(UserManager<ApplicationUser> userManager, IDashboardService dashboardService, IEmailSender emailSender)
        {
            _userManager = userManager;
            _dashboardService = dashboardService;
            _emailSender = emailSender;
        }

        [HttpPatch("set-verified/{userId}")]
        public async Task<IActionResult> SetUserVerified(string userId, [FromBody] SetVerifiedDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var allUserIds = await _dashboardService.GetAllUserIdsAsync();
            var entityMapping = allUserIds.FirstOrDefault(x => x.EntityID == userId);
            if (entityMapping.UserID == null)
            {
                return NotFound(new { Message = "Entity ID not found in Hotels, TourismCompanies, or TourGuides." });
            }


            var user = await _userManager.FindByIdAsync(entityMapping.UserID);
            if (user == null)
            {
                return NotFound(new { Message = $"User with ID {entityMapping.UserID} not found." });
            }

            if (user.Email != null)
            {
                var message = new Message(new[] { user.Email }, "Verification Status Updated", $"Your verification status has been set to (Verified).");
                await _emailSender.SendEmailAsync(message);
            }

            user.IsVerified = model.IsVerified;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Failed to update user verification status.", Errors = result.Errors.Select(e => e.Description) });
            }

            return Ok(new
            {
                Message = $"User verification status set to {model.IsVerified}. and Email Sent to him To Notify Hime",
                UserID = entityMapping.UserID,
                EntityType = entityMapping.EntityType
            });
        }
    }
    public class SetVerifiedDto
    {
        public bool IsVerified { get; set; }
    }

}
