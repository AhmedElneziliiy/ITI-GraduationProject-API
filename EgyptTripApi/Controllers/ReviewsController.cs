using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.ReviewsDTOs;
using Utility.Services.IService;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost("hotel")]
        [Authorize(Roles = "Tourist")]
        public async Task<ActionResult<ReviewResponseDto>> CreateHotelReview([FromBody] CreateHotelReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var review = await _reviewService.CreateHotelReviewAsync(dto);
                return CreatedAtAction(nameof(GetReview), new { reviewId = review.ReviewId }, review);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpPost("package")]
        [Authorize(Roles = "Tourist")]
        public async Task<ActionResult<ReviewResponseDto>> CreatePackageReview([FromBody] CreatePackageReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var review = await _reviewService.CreatePackageReviewAsync(dto);
                return CreatedAtAction(nameof(GetReview), new { reviewId = review.ReviewId }, review);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpPost("guide")]
        [Authorize(Roles = "Tourist")]
        public async Task<ActionResult<ReviewResponseDto>> CreateGuideReview([FromBody] CreateGuideReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var review = await _reviewService.CreateGuideReviewAsync(dto);
                return CreatedAtAction(nameof(GetReview), new { reviewId = review.ReviewId }, review);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewResponseDto>>> GetAllReviews()
        {
            try
            {
                var reviews = await _reviewService.GetAllReviewsAsync();
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("{reviewId}")]
        public async Task<ActionResult<ReviewResponseDto>> GetReview(string reviewId)
        {
            try
            {
                var review = await _reviewService.GetReviewByIdAsync(reviewId);
                if (review == null)
                    return NotFound(new { Errors = new[] { "Review not found" } });
                return Ok(review);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("hotel/{hotelId}")]
        public async Task<ActionResult<IEnumerable<ReviewResponseDto>>> GetReviewsByHotelId(string hotelId)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByHotelIdAsync(hotelId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("package/{packageId}")]
        public async Task<ActionResult<IEnumerable<ReviewResponseDto>>> GetReviewsByPackageId(string packageId)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByPackageIdAsync(packageId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("guide/{guideId}")]
        public async Task<ActionResult<IEnumerable<ReviewResponseDto>>> GetReviewsByGuideId(string guideId)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByGuideIdAsync(guideId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpPut("{reviewId}")]
        //[Authorize(Roles = "Tourist,Admin")]
        public async Task<ActionResult<ReviewResponseDto>> UpdateReview(string reviewId, [FromBody] UpdateReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var review = await _reviewService.UpdateReviewAsync(reviewId, dto);
                if (review == null)
                    return NotFound(new { Errors = new[] { "Review not found" } });
                return Ok(review);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpDelete("{reviewId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteReview(string reviewId)
        {
            try
            {
                var success = await _reviewService.DeleteReviewAsync(reviewId);
                if (!success)
                    return NotFound(new { Errors = new[] { "Review not found" } });
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }
    }
}