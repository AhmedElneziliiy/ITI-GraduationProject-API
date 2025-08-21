using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccess.Repository
{
    public class RoomRepository : IRoomRepository
    {
        private readonly EgyptTripDbContext _context;

        public RoomRepository(EgyptTripDbContext context)
        {
            _context = context;
        }

        public async Task AddRoomAsync(Room room)
        {
            await _context.Rooms.AddAsync(room);
            await _context.SaveChangesAsync();
        }

        public async Task<Room> GetRoomByIdAsync(string roomId)
        {
            return await _context.Rooms
                .Include(r => r.Hotel)
                .Include(r => r.Photos)
                .FirstOrDefaultAsync(r => r.RoomID == roomId);
        }

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            return await _context.Rooms
                .Include(r => r.Hotel)
                .Include(r => r.Photos)
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetRoomsByHotelIdAsync(string hotelId)
        {
            return await _context.Rooms
                .Include(r => r.Hotel)
                .Include(r => r.Photos)
                .Where(r => r.HotelID == hotelId)
                .ToListAsync();
        }

        public async Task UpdateRoomAsync(Room room)
        {
            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRoomAsync(string roomId)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                await _context.SaveChangesAsync();
            }
        }
    }
}
