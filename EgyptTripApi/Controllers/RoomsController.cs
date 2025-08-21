using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.RoomsDTOs;
using Utility.Helpers;
using Utility.Services.IService;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomResponseDto>>> GetAllRooms()
        {
            try
            {
                var rooms = await _roomService.GetAllRoomsAsync();
                return Ok(rooms);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpGet("{roomId}")]
        public async Task<ActionResult<RoomResponseDto>> GetRoom(string roomId)
        {
            try
            {
                var room = await _roomService.GetRoomByIdAsync(roomId);
                if (room == null)
                    return NotFound(new { Errors = new[] { "Room not found" } });
                return Ok(room);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpPut("{roomId}")]
        //[Authorize(Roles = "Hotel,Admin")]
        [VerifiedOnly]
        public async Task<ActionResult<RoomResponseDto>> UpdateRoom(string roomId, [FromForm] UpdateRoomDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            try
            {
                var room = await _roomService.UpdateRoomAsync(roomId, dto);
                if (room == null)
                    return NotFound(new { Errors = new[] { "Room not found" } });
                return Ok(room);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }

        [HttpDelete("{roomId}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRoom(string roomId)
        {
            try
            {
                var success = await _roomService.DeleteRoomAsync(roomId);
                if (!success)
                    return NotFound(new { Errors = new[] { "Room not found" } });
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Errors = new[] { ex.Message } });
            }
        }
    }
}
