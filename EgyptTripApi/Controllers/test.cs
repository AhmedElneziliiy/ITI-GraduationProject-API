using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class testController : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles ="Tourist")]
        public IActionResult Get()
        {
            return Ok("Test endpoint is working!");
        }

    }
}
