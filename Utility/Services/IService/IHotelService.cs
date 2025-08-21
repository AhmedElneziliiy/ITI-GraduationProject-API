using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.HotelsDTOs;
using Models.DTOs.RoomsDTOs;

namespace Utility.Services.IService
{
    public interface IHotelService
    {
        Task<IEnumerable<HotelResponseDto>> GetAllHotelsAsync();
        Task<HotelResponseDto> GetHotelByIdAsync(string hotelId);
        Task<HotelResponseDto> UpdateHotelAsync(string hotelId, UpdateHotelDto dto);
        Task DeleteHotelAsync(string hotelId);
        Task<IEnumerable<RoomResponseDto>> GetHotelRoomsAsync(string hotelId);
        Task<RoomResponseDto> AddRoomAsync(string hotelId, CreateRoomDto dto);
        Task<IEnumerable<HotelResponseDto>> GetHotelsByUserAsync(string userId);
    }
}
