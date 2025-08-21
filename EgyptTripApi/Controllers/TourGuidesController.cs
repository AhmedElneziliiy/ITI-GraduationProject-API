using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.TourGuideDTOs;
using Utility.Helpers;
using Utility.Services.IService;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TourGuidesController : ControllerBase
    {
        private readonly ITourGuideService _tourGuideService;

        public TourGuidesController(ITourGuideService tourGuideService)
        {
            _tourGuideService = tourGuideService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllTourGuides()
        {
            try
            {
                var guides = await _tourGuideService.GetAllTourGuidesAsync();
                return Ok(guides);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }
        [HttpGet("{guideId}")]
        public async Task<IActionResult> GetTourGuide(string guideId)
        {
            try
            {
                var guide = await _tourGuideService.GetTourGuide(guideId);
                return Ok(guide);
            }
            catch (Exception ex)
            {
                return NotFound(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpPut("{guideId}")]
        //[Authorize(Roles = "TourGuide")]
        [VerifiedOnly]
        public async Task<IActionResult> UpdateTourGuide(string guideId, [FromForm] UpdateTourGuideDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var response = await _tourGuideService.UpdateTourGuideAsync(guideId, dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpDelete("{guideId}")]
        //[Authorize(Roles = "TourGuide,Admin")]
        public async Task<IActionResult> DeleteTourGuide(string guideId)
        {
            try
            {
                await _tourGuideService.DeleteTourGuideAsync(guideId);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }
    }
}
