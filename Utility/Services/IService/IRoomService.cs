using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.RoomsDTOs;

namespace Utility.Services.IService
{
    public interface IRoomService
    {
        Task<RoomResponseDto> CreateRoomAsync(CreateRoomDto dto);
        Task<RoomResponseDto> GetRoomByIdAsync(string roomId);
        Task<IEnumerable<RoomResponseDto>> GetAllRoomsAsync();
        Task<IEnumerable<RoomResponseDto>> GetRoomsByHotelIdAsync(string hotelId);
        Task<RoomResponseDto> UpdateRoomAsync(string roomId, UpdateRoomDto dto);
        Task<bool> DeleteRoomAsync(string roomId);
    }
}
