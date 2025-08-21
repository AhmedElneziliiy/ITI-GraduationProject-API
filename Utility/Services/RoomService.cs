
using AutoMapper;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.DTOs.RoomsDTOs;
using Models.Entities;
using Utility.Services.IService;

namespace Utility.Services
{
    public class RoomService : IRoomService
    {
        private readonly IPhotoService _photoService;
        private readonly IRoomRepository _roomRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly EgyptTripDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RoomService(
            IRoomRepository roomRepository,
            UserManager<ApplicationUser> userManager,
            IMapper mapper,
            EgyptTripDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IPhotoService photoService)
        {
            _roomRepository = roomRepository;
            _userManager = userManager;
            _mapper = mapper;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _photoService = photoService;
        }

        public async Task<RoomResponseDto> CreateRoomAsync(CreateRoomDto dto)
        {
            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Hotel"))
                throw new Exception("User not found or not a Hotel");

            var hotel = await _context.Hotels.FirstOrDefaultAsync(h => h.UserID == user.Id);
            if (hotel == null)
                throw new Exception("Hotel not found");

            var room = _mapper.Map<Room>(dto);
            room.RoomID = Guid.NewGuid().ToString();
            room.HotelID = hotel.HotelID;

            await _roomRepository.AddRoomAsync(room);
            await _context.SaveChangesAsync(); // Save room first
            // Handle photo uploads
            if (dto.Photos != null && dto.Photos.Any())
            {
                foreach (var photoFile in dto.Photos)
                {
                    var uploadResult = await _photoService.AddPhotoAsync(photoFile);
                    if (uploadResult.Error == null)
                    {
                        _context.Photos.Add(new Photo
                        {
                            Url = uploadResult.SecureUrl.ToString(),
                            PublicId = uploadResult.PublicId,
                            EntityId = room.RoomID,
                            EntityType = "Room"
                        });
                    }
                }
                await _context.SaveChangesAsync();
            }
            var response = _mapper.Map<RoomResponseDto>(room);
            response.HotelName = hotel.HotelName;
            response.PhotoUrls = room.Photos.Select(p => p.Url).ToList();
            return response;
        }

        public async Task<RoomResponseDto> GetRoomByIdAsync(string roomId)
        {
            var room = await _roomRepository.GetRoomByIdAsync(roomId);
            if (room == null)
                return null;

            var photos = await _context.Photos
             .Where(p => p.EntityId == roomId && p.EntityType == "Room")
             .Select(p => p.Url)
             .ToListAsync();

            var response = _mapper.Map<RoomResponseDto>(room);
            response.HotelName = room.Hotel?.HotelName;
            response.PhotoUrls = photos;
            return response;
        }

        /// <summary>
        /// / Gets all rooms with their hotel names and photo URLs.
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<RoomResponseDto>> GetAllRoomsAsync()
        {
            var rooms = await _roomRepository.GetAllRoomsAsync();
            var responses = _mapper.Map<IEnumerable<RoomResponseDto>>(rooms);

            var photos = await _context.Photos
             .Where(p => p.EntityType == "Room")
             .Select(p => new { p.Url ,p.EntityId})
             .ToListAsync();

            foreach (var response in responses)
            {
                var hotel = await _context.Hotels.FirstOrDefaultAsync(h => h.HotelID == response.HotelId);
                response.HotelName = hotel?.HotelName;
                response.PhotoUrls = photos.Where(p=>p.EntityId == response.RoomId).Select(p=>p.Url).ToList();
            }
            return responses;
        }

        public async Task<IEnumerable<RoomResponseDto>> GetRoomsByHotelIdAsync(string hotelId)
        {
            var rooms = await _roomRepository.GetRoomsByHotelIdAsync(hotelId);
            var responses = _mapper.Map<IEnumerable<RoomResponseDto>>(rooms);
            
            var hotel = await _context.Hotels.FirstOrDefaultAsync(h => h.HotelID == hotelId);
           
            foreach (var response in responses)
            {
                response.HotelName = hotel?.HotelName;
                response.PhotoUrls = rooms.First(r => r.RoomID == response.RoomId).Photos.Select(p => p.Url).ToList();
            }
            return responses;
        }

        public async Task<RoomResponseDto> UpdateRoomAsync(string roomId, UpdateRoomDto dto)
        {
            var room = await _context.Rooms
                .Include(r => r.Photos)
                .FirstOrDefaultAsync(r => r.RoomID == roomId);
            if (room == null)
                return null;

            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || (!await _userManager.IsInRoleAsync(user, "Hotel") && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized to update room");

            var hotel = await _context.Hotels.FirstOrDefaultAsync(h => h.UserID == user.Id);
            if (hotel == null || (hotel.HotelID != room.HotelID && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized for this room");

            _mapper.Map(dto, room);

            // Handle photo uploads
            if (dto.Photos != null && dto.Photos.Any())
            {
                foreach (var photo in room.Photos.ToList())
                {
                    await _photoService.DeletePhotoAsync(photo.PublicId);
                    _context.Photos.Remove(photo);
                }

                foreach (var photoFile in dto.Photos)
                {
                    var uploadResult = await _photoService.AddPhotoAsync(photoFile);
                    if (uploadResult.Error == null)
                    {
                        _context.Photos.Add(new Photo
                        {
                            Url = uploadResult.SecureUrl.ToString(),
                            PublicId = uploadResult.PublicId,
                            EntityId = roomId,
                            EntityType = "Room"
                        });
                    }
                }
            }
            await _roomRepository.UpdateRoomAsync(room);
            await _context.SaveChangesAsync();
            


            var response = _mapper.Map<RoomResponseDto>(room);

            var photos = await _context.Photos
                .Where(p => p.EntityId == roomId && p.EntityType == "Room")
                .Select(p => p.Url)
                .ToListAsync();

            response.HotelName = hotel?.HotelName;
            response.PhotoUrls = photos;
            return response;
        }

        public async Task<bool> DeleteRoomAsync(string roomId)
        {
            var room = await _roomRepository.GetRoomByIdAsync(roomId);
            if (room == null)
                return false;

            if (await _context.Bookings.AnyAsync(b => b.RoomID == roomId))
                throw new Exception("Cannot delete room with associated bookings");

            await _roomRepository.DeleteRoomAsync(roomId);
            return true;
        }
    }
}
