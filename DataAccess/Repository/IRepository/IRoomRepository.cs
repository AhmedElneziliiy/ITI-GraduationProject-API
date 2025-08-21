using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.Entities;

namespace DataAccess.Repository.IRepository
{
    public interface IRoomRepository
    {
        Task AddRoomAsync(Room room);
        Task<Room> GetRoomByIdAsync(string roomId);
        Task<IEnumerable<Room>> GetAllRoomsAsync();
        Task<IEnumerable<Room>> GetRoomsByHotelIdAsync(string hotelId);
        Task UpdateRoomAsync(Room room);
        Task DeleteRoomAsync(string roomId);
    }
}
