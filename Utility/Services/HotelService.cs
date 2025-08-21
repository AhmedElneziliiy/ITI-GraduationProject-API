using AutoMapper;
using DataAccess.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.DTOs.HotelsDTOs;
using Models.DTOs.RoomsDTOs;
using Models.Entities;
using Utility.Services.IService;

namespace Utility.Services
{
    public class HotelService : IHotelService
    {
        private readonly IPhotoService _photoService;
        private readonly EgyptTripDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HotelService(
            IPhotoService photoService,
            EgyptTripDbContext context,
            UserManager<ApplicationUser> userManager,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userManager = userManager;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _photoService = photoService;
        }

        public async Task<IEnumerable<HotelResponseDto>> GetAllHotelsAsync()
        {
            var hotels = await _context.Hotels
             .Include(h => h.Rooms)
             .ToListAsync();

            var hotelIds = hotels.Select(h => new{ h.HotelID,h.UserID}).ToList();

            var photos = await _context.Photos.Where(p => p.EntityType == "Hotel")
                .Select(p => new { p.EntityId, p.Url }).ToListAsync();
            
            return hotels.Select(h => new HotelResponseDto
            {
                HotelID = h.HotelID,
                HotelName = h.HotelName,
                //IsVerified = h.IsVerified,
                Address = h.Address,
                Description = h.Description,
                Rating = h.Rating,
                ContactEmail = h.ContactEmail,
                ContactPhone = h.ContactPhone,
                TotalRooms = h.Rooms.Count,
                AvailableRooms = h.Rooms.Count(r => r.IsAvailable),
                PhotoUrls = photos.Where(p => p.EntityId == h.HotelID)
                    .Select(p => p.Url)
                    .ToList()
            });
            
        }
        

        public async Task<HotelResponseDto> UpdateHotelAsync(string hotelId, UpdateHotelDto dto)
        {
            var hotel = await _context.Hotels.FindAsync(hotelId);
            if (hotel == null)
                throw new Exception("Hotel not found");

            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || (!await _userManager.IsInRoleAsync(user, "Hotel") && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized to update hotel");

            if (hotel.UserID != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
                throw new Exception("User not authorized for this hotel");

            hotel.HotelName = dto.HotelName;
            hotel.Address = dto.Address;
            hotel.Description = dto.Description;
            hotel.ContactEmail = dto.ContactEmail;
            hotel.ContactPhone = dto.ContactPhone;
           
            // Handle photo uploads
            if (dto.Photos != null && dto.Photos.Any())
            {
                // Optionally, delete existing photos
                foreach (var photo in hotel.Photos.ToList())
                {
                    await _photoService.DeletePhotoAsync(photo.PublicId);
                    _context.Photos.Remove(photo);
                }

                // Upload new photos
                foreach (var photoFile in dto.Photos)
                {
                    var uploadResult = await _photoService.AddPhotoAsync(photoFile);
                    if (uploadResult.Error == null)
                    {
                        _context.Photos.Add(new Photo
                        {
                            Url = uploadResult.SecureUrl.ToString(),
                            PublicId = uploadResult.PublicId,
                            EntityId = hotelId,
                            EntityType = "Hotel"
                        });
                    }
                }
            }
            await _context.SaveChangesAsync();
            return await GetHotelByIdAsync(hotelId);
        }

        public async Task<HotelResponseDto> GetHotelByIdAsync(string hotelId)
        {
            var hotel = await _context.Hotels
                .Include(h => h.Rooms)
                .Include(h => h.Photos)
                .FirstOrDefaultAsync(h => h.HotelID == hotelId);
            
            var photos = await _context.Photos
                .Where(p => p.EntityId == hotelId && p.EntityType == "Hotel")
                .Select(p=>p.Url)
                .ToListAsync();

            if (hotel == null)
                throw new Exception("Hotel not found");

            return new HotelResponseDto
            {
                HotelID = hotel.HotelID,
                HotelName = hotel.HotelName,
                Address = hotel.Address,
                Description = hotel.Description,
                Rating = hotel.Rating,
                ContactEmail = hotel.ContactEmail,
                ContactPhone = hotel.ContactPhone,
                TotalRooms = hotel.Rooms.Count,
                AvailableRooms = hotel.Rooms.Count(r => r.IsAvailable),
                PhotoUrls = photos
            };
        }
        public async Task DeleteHotelAsync(string hotelId)
        {
            var hotel = await _context.Hotels.FindAsync(hotelId);
            if (hotel == null)
                throw new Exception("Hotel not found");

            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || (!await _userManager.IsInRoleAsync(user, "Hotel") && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized to delete hotel");

            if (hotel.UserID != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
                throw new Exception("User not authorized for this hotel");

            var hotelUser = await _userManager.FindByIdAsync(hotel.UserID);
            if (await _context.Rooms.AnyAsync(r => r.HotelID == hotelId))
                throw new Exception("Cannot delete hotel with associated rooms");

            _context.Hotels.Remove(hotel);
            if (hotelUser != null)
                await _userManager.DeleteAsync(hotelUser);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<RoomResponseDto>> GetHotelRoomsAsync(string hotelId)
        {
            var hotel = await _context.Hotels.FindAsync(hotelId);
            if (hotel == null)
                throw new Exception("Hotel not found");

            var rooms = await _context.Rooms
                .Include(r => r.Hotel)
                .Include(r => r.Photos)
                .Where(r => r.HotelID == hotelId)
                .ToListAsync();
           
            var photos = await _context.Photos
              .Where(p => p.EntityType == "Room")
              .Select(p => new { p.Url, p.EntityId })
              .ToListAsync();
            return rooms.Select(r => new RoomResponseDto
            {
                RoomId = r.RoomID,
                HotelId = r.HotelID,
                HotelName = r.Hotel?.HotelName,
                RoomType = r.RoomType,
                PricePerNight = r.PricePerNight,
                IsAvailable = r.IsAvailable,
                PhotoUrls = photos.Where(x=> x.EntityId == r.RoomID).Select(p=>p.Url).ToList()
            });

            //return _mapper.Map<IEnumerable<RoomResponseDto>>(rooms);
        }

        public async Task<RoomResponseDto> AddRoomAsync(string hotelId, CreateRoomDto dto)
        {
            var hotel = await _context.Hotels.FindAsync(hotelId);
            if (hotel == null)
                throw new Exception("Hotel not found");

            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || (!await _userManager.IsInRoleAsync(user, "Hotel") && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized to add room");

            if (hotel.UserID != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
                throw new Exception("User not authorized for this hotel");

            var room = _mapper.Map<Room>(dto);
            room.RoomID = Guid.NewGuid().ToString();
            room.HotelID = hotelId;
            room.Photos = new List<Photo>(); // Initialize Photos collection

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync(); // Save room to get RoomID

            if (dto.Photos != null && dto.Photos.Any())
            {
                foreach (var photoFile in dto.Photos)
                {
                    var uploadResult = await _photoService.AddPhotoAsync(photoFile);
                    if (uploadResult.Error == null)
                    {
                        var photo = new Photo
                        {
                            Url = uploadResult.SecureUrl.ToString(),
                            PublicId = uploadResult.PublicId,
                            EntityId = room.RoomID,
                            EntityType = "Room"
                        };
                        _context.Photos.Add(photo);
                        room.Photos.Add(photo); // Add to navigation property
                    }
                    else
                    {
                        throw new Exception($"Photo upload failed: {uploadResult.Error.Message}");
                    }
                }
                await _context.SaveChangesAsync();
            }

            var response = _mapper.Map<RoomResponseDto>(room);
            response.HotelName = hotel.HotelName;
            response.PhotoUrls = room.Photos.Select(p => p.Url).ToList(); // Should now contain URLs
            return response;
        }

        public async Task<IEnumerable<HotelResponseDto>> GetHotelsByUserAsync(string userId)
        {
            var hotels = await _context.Hotels
                .Include(h => h.Rooms)
                .Where(h => h.UserID == userId)
                .ToListAsync();

            return hotels.Select(h => new HotelResponseDto
            {
                HotelID = h.HotelID,
                HotelName = h.HotelName,
                Address = h.Address,
                Description = h.Description,
                Rating = h.Rating,
                ContactEmail = h.ContactEmail,
                ContactPhone = h.ContactPhone,
                TotalRooms = h.Rooms.Count,
                AvailableRooms = h.Rooms.Count(r => r.IsAvailable)
            });
        }
    }
}
