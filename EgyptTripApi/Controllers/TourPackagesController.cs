using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DestinationDTOs;
using Models.DTOs.TourPackagesDTOs;
using Utility.Helpers;
using Utility.Services.IService;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TourPackagesController : ControllerBase
    {
        private readonly ITourPackageService _tourPackageService;

        public TourPackagesController(ITourPackageService tourPackageService)
        {
            _tourPackageService = tourPackageService;
        }

        [HttpPost]
        //[Authorize(Roles = "TourismCompany,Admin")]
        [VerifiedOnly]
        public async Task<ActionResult<TourPackageResponseDto>> CreateTourPackage([FromForm] CreateTourPackageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var tourPackage = await _tourPackageService.CreateTourPackageAsync(dto);
                return CreatedAtAction(nameof(GetTourPackage), new { packageId = tourPackage.PackageId }, tourPackage);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TourPackageResponseDto>>> GetAllTourPackages()
        {
            try
            {
                var tourPackages = await _tourPackageService.GetAllTourPackagesAsync();
                return Ok(tourPackages);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("{packageId}")]
        public async Task<ActionResult<TourPackageResponseDto>> GetTourPackage(string packageId)
        {
            try
            {
                var tourPackage = await _tourPackageService.GetTourPackageByIdAsync(packageId);
                if (tourPackage == null)
                    return NotFound(new { Errors = new[] { "Tour package not found" } });
                return Ok(tourPackage);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("company/{companyId}")] //paination
        public async Task<ActionResult<IEnumerable<TourPackageResponseDto>>> GetTourPackagesByCompanyId(string companyId)
        {
            try
            {
                var tourPackages = await _tourPackageService.GetTourPackagesByCompanyIdAsync(companyId);
                return Ok(tourPackages);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("{packageId}/destinations")]
        public async Task<ActionResult<IEnumerable<DestinationResponseDto>>> GetDestinationsByPackageId(string packageId)
        {
            try
            {
                var destinations = await _tourPackageService.GetDestinationsByPackageIdAsync(packageId);
                return Ok(destinations);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpPut("{packageId}")]
        //[Authorize(Roles = "TourismCompany,Admin")]
        [VerifiedOnly]
        public async Task<ActionResult<TourPackageResponseDto>> UpdateTourPackage(string packageId, [FromForm] UpdateTourPackageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var tourPackage = await _tourPackageService.UpdateTourPackageAsync(packageId, dto);
                if (tourPackage == null)
                    return NotFound(new { Errors = new[] { "Tour package not found" } });
                return Ok(tourPackage);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpDelete("{packageId}")]
        //[Authorize(Roles = "Admin")]
        [VerifiedOnly]
        public async Task<IActionResult> DeleteTourPackage(string packageId)
        {
            try
            {
                var success = await _tourPackageService.DeleteTourPackageAsync(packageId);
                if (!success)
                    return NotFound(new { Errors = new[] { "Tour package not found" } });
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }
    }
}
