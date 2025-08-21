
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Models.DTOs.AccountDTOs;
using Models.Entities;
using Utility.Helpers;
using Utility.Services.IService;
using System.Security.Claims;
using static Models.Enums.Roles;

namespace EgyptTripApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;


        public AccountController(IAuthService authService, IEmailSender emailSender, UserManager<ApplicationUser>  userManager)
        {
            _authService = authService;
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [HttpPost("register/tourist")]
        public async Task<IActionResult> RegisterTourist([FromBody] RegisterTouristDto model)
        {
            var response = await _authService.RegisterTouristAsync(model);
           
            if (!response.Success && response.Message is null)
                return BadRequest(new { response.Errors});
            
            if(response.Message is not null && response.Success == false)
                return BadRequest(new { response.Message });

            return Ok(new { response.Token, response.Message });
        }

        [HttpPost("register/tourguide")]
        public async Task<IActionResult> RegisterTourGuide([FromBody] RegisterTourGuideDto model)
        {
            var response = await _authService.RegisterTourGuideAsync(model);
            if (!response.Success && response.Message is null)
                return BadRequest(new { response.Errors });

            if (response.Message is not null && response.Success == false)
                return BadRequest(new { response.Message });

            return Ok(new { response.Token, response.Message });
        }

        [HttpPost("register/hotel")]
        public async Task<IActionResult> RegisterHotel([FromBody] RegisterHotelDto model)
        {
            var response = await _authService.RegisterHotelAsync(model);
           
            if (!response.Success && response.Message is null)
                return BadRequest(new { response.Errors });

            if (response.Message is not null && response.Success == false)
                return BadRequest(new { response.Message });

            return Ok(new { response.Token, response.Message });
        }

        [HttpPost("register/tourismcompany")]
        public async Task<IActionResult> RegisterTourismCompany([FromBody] RegisterTourismCompanyDto model)
        {
            var response = await _authService.RegisterTourismCompanyAsync(model);
            
            if (!response.Success && response.Message is null)
                return BadRequest(new { response.Errors });

            if (response.Message is not null && response.Success == false)
                return BadRequest(new { response.Message });

            return Ok(new { response.Token, response.Message });
        }

        [HttpPost("register/admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterAdminDto model)
        {
            // TODO: Restrict access to admin roles only
            var response = await _authService.RegisterAdminAsync(model);
            
            if (!response.Success && response.Message is null)
                return BadRequest(new { response.Errors });

            if (response.Message is not null && response.Success == false)
                return BadRequest(new { response.Message });

            return Ok(new { response.Token, response.Message });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var response = await _authService.LoginAsync(model);
            if (!response.Success)
                return Unauthorized(new { response.Message });
            return Ok(new { response.Token, response.Message });
        }
        [HttpPost("forgotpassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
                
            var user = await _userManager.FindByEmailAsync(model.Email!);
            if (user == null)
                return BadRequest(new { Message = "Invalid Request" });
            
            var token= await _userManager.GeneratePasswordResetTokenAsync(user);
            var urlEncodedToken = System.Net.WebUtility.UrlEncode(token);

            var param =new Dictionary<string, string?>
            {
                {"token", urlEncodedToken},
                {"email", user.Email!},
            };

            var callback = QueryHelpers.AddQueryString(model.ClientUri!, param);
            var body =
            $"Reset your password using the link below:\n{urlEncodedToken}\n\n" + "            \n" +
            $"Or copy the raw token MANUALLY:\n{token}";

            var message = new Message([user.Email!], "Reset Password", body, null);

            await _emailSender.SendEmailAsync(message);
            
            return Ok(new { Message = "Reset password link has been sent to your email" });
        }

        [HttpPost("resetpassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPassword)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByEmailAsync(resetPassword.Email!);
            if (user == null)
                return BadRequest(new { Message = "Invalid Request" });

            var result = await _userManager.ResetPasswordAsync(user, resetPassword.Token!, resetPassword.Password!);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToArray();
                return BadRequest(new { Message = "Password reset failed", Errors = errors });
            }

            return Ok(new { Message = "Password has been reset successfully" });
        }
    }

}
       
