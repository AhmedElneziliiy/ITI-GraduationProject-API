using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DestinationDTOs;
using Utility.Services.IService;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DestinationsController : ControllerBase
    {
        private readonly IDestinationService _destinationService;

        public DestinationsController(IDestinationService destinationService)
        {
            _destinationService = destinationService;
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<DestinationResponseDto>> CreateDestination([FromBody] CreateDestinationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var destination = await _destinationService.CreateDestinationAsync(dto);
                return CreatedAtAction(nameof(GetDestination), new { destinationId = destination.DestinationId }, destination);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DestinationResponseDto>>> GetAllDestinations()
        {
            try
            {
                var destinations = await _destinationService.GetAllDestinationsAsync();
                return Ok(destinations);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("{destinationId}")]
        public async Task<ActionResult<DestinationResponseDto>> GetDestination(string destinationId)
        {
            try
            {
                var destination = await _destinationService.GetDestinationByIdAsync(destinationId);
                if (destination == null)
                    return NotFound(new { Errors = new[] { "Destination not found" } });
                return Ok(destination);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpPut("{destinationId}")]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<DestinationResponseDto>> UpdateDestination(string destinationId, [FromBody] UpdateDestinationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var destination = await _destinationService.UpdateDestinationAsync(destinationId, dto);
                if (destination == null)
                    return NotFound(new { Errors = new[] { "Destination not found" } });
                return Ok(destination);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpDelete("{destinationId}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDestination(string destinationId)
        {
            try
            {
                var success = await _destinationService.DeleteDestinationAsync(destinationId);
                if (!success)
                    return NotFound(new { Errors = new[] { "Destination not found" } });
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }
    }
}
