using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Identity;
using Models.DTOs.BookingDTOs;
using Models.Entities;
using static Models.Enums.Roles;
using Utility.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Utility.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EgyptTripDbContext _context;
        private readonly IMapper _mapper;

        public BookingService(
            IBookingRepository bookingRepository,
            UserManager<ApplicationUser> userManager,
            EgyptTripDbContext context,
            IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _userManager = userManager;
            _context = context;
            _mapper = mapper;
        }

        public async Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto)
        {
            if (dto.BookingDate < DateTime.UtcNow)
                throw new Exception("Booking date must be in the future");

            var tourist = await _userManager.FindByEmailAsync(dto.TouristEmail);
            if (tourist == null || !await _userManager.IsInRoleAsync(tourist, Role.Tourist.ToString()))
                throw new Exception("Invalid tourist email");

            string? packageId = null, hotelId = null, roomId = null, guideId = null;
            if (!string.IsNullOrEmpty(dto.PackageID))
            {
                var package = await _context.TourPackages.FindAsync(dto.PackageID);
                if (package == null)
                    throw new Exception("Invalid tour package ID");
                if (dto.BookingDate < package.StartDate || dto.BookingDate > package.EndDate)
                    throw new Exception("Booking date must be within tour package dates");
                packageId = package.PackageID;
            }
            else if (!string.IsNullOrEmpty(dto.HotelEmail))
            {
                var hotelUser = await _userManager.FindByEmailAsync(dto.HotelEmail);
                if (hotelUser == null || !await _userManager.IsInRoleAsync(hotelUser, Role.Hotel.ToString()))
                    throw new Exception("Invalid hotel email");
                var hotel = await _context.Hotels.FirstOrDefaultAsync(h => h.UserID == hotelUser.Id);
                hotelId = hotel?.HotelID;
                if (!string.IsNullOrEmpty(dto.RoomID))
                {
                    var room = await _context.Rooms.FindAsync(dto.RoomID);
                    if (room == null || room.HotelID != hotelId || !room.IsAvailable)
                        throw new Exception("Invalid or unavailable room");
                    roomId = room.RoomID;
                }
            }
            else if (!string.IsNullOrEmpty(dto.TourGuideEmail))
            {
                var tourGuideUser = await _userManager.FindByEmailAsync(dto.TourGuideEmail);
                if (tourGuideUser == null || !await _userManager.IsInRoleAsync(tourGuideUser, Role.TourGuide.ToString()))
                    throw new Exception("Invalid tour guide email");
                var tourGuide = await _context.TourGuides.FirstOrDefaultAsync(t => t.UserID == tourGuideUser.Id);
                guideId = tourGuide?.GuideID;
            }
            else
            {
                throw new Exception("At least one provider (TourPackage, Hotel, or TourGuide) must be specified");
            }

            var booking = new Booking
            {
                BookingID = Guid.NewGuid().ToString(),
                UserID = tourist.Id,
                PackageID = packageId,
                HotelID = hotelId,
                RoomID = roomId,
                GuideID = guideId,
                BookingDate = dto.BookingDate,
                TotalPrice = dto.TotalPrice,
                Status = "Pending"
            };

            await _bookingRepository.AddAsync(booking);
            return await MapToResponseDto(booking);
        }

        public async Task<BookingResponseDto> GetBookingByIdAsync(string bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                throw new Exception("Booking not found");
            return await MapToResponseDto(booking);
        }

        public async Task<IEnumerable<BookingResponseDto>> GetBookingsByTouristAsync(string touristEmail)
        {
            var tourist = await _userManager.FindByEmailAsync(touristEmail);
            if (tourist == null || !await _userManager.IsInRoleAsync(tourist, Role.Tourist.ToString()))
                throw new Exception("Invalid tourist email");

            var bookings = await _bookingRepository.GetByTouristAsync(tourist.Id);
            return await Task.WhenAll(bookings.Select(MapToResponseDto));
        }

        public async Task<IEnumerable<BookingResponseDto>> GetBookingsByProviderAsync(string providerEmail)
        {
            var provider = await _userManager.FindByEmailAsync(providerEmail);
            if (provider == null)
                throw new Exception("Invalid provider email");

            var roles = await _userManager.GetRolesAsync(provider);
            string providerType = roles.FirstOrDefault(r => r == Role.TourGuide.ToString() || r == Role.Hotel.ToString() || r == Role.TourismCompany.ToString());
            if (string.IsNullOrEmpty(providerType))
                throw new Exception("User is not a valid provider");

            string providerId = providerType switch
            {
                "TourGuide" => (await _context.TourGuides.FirstOrDefaultAsync(t => t.UserID == provider.Id))?.GuideID,
                "Hotel" => (await _context.Hotels.FirstOrDefaultAsync(h => h.UserID == provider.Id))?.HotelID,
                "TourismCompany" => (await _context.TourismCompanies.FirstOrDefaultAsync(c => c.UserID == provider.Id))?.CompanyID,
                _ => null
            };
            if (providerId == null)
                throw new Exception("Provider not found");

            var bookings = await _bookingRepository.GetByProviderAsync(providerId, providerType);
            return await Task.WhenAll(bookings.Select(MapToResponseDto));
        }

        public async Task<IEnumerable<BookingResponseDto>> GetBookingsByStatusAsync(string status)
        {
            var bookings = await _bookingRepository.GetByStatusAsync(status);
            return await Task.WhenAll(bookings.Select(MapToResponseDto));
        }

        public async Task<BookingResponseDto> UpdateBookingAsync(string bookingId, UpdateBookingDto dto)
        {
            if (dto.BookingDate < DateTime.UtcNow)
                throw new Exception("Booking date must be in the future");

            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                throw new Exception("Booking not found");

            if (booking.PackageID != null)
            {
                var package = await _context.TourPackages.FindAsync(booking.PackageID);
                if (package != null && (dto.BookingDate < package.StartDate || dto.BookingDate > package.EndDate))
                    throw new Exception("Booking date must be within tour package dates");
            }

            booking.BookingDate = dto.BookingDate;
            booking.TotalPrice = dto.TotalPrice;
            booking.Status = dto.Status;

            await _bookingRepository.UpdateAsync(booking);
            return await MapToResponseDto(booking);
        }

        public async Task DeleteBookingAsync(string bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                throw new Exception("Booking not found");

            await _bookingRepository.DeleteAsync(bookingId);
        }

        private async Task<BookingResponseDto> MapToResponseDto(Booking booking)
        {
            var response = _mapper.Map<BookingResponseDto>(booking);
            response.TouristEmail = (await _userManager.FindByIdAsync(booking.UserID))?.Email ?? string.Empty;
            if (booking.GuideID != null)
                response.TourGuideName = (await _context.TourGuides.FindAsync(booking.GuideID))?.GuideName;
            if (booking.HotelID != null)
                response.HotelName = (await _context.Hotels.FindAsync(booking.HotelID))?.HotelName;
            if (booking.RoomID != null)
                response.RoomType = (await _context.Rooms.FindAsync(booking.RoomID))?.RoomType;
            if (booking.PackageID != null)
                response.PackageName = (await _context.TourPackages.FindAsync(booking.PackageID))?.PackageName;
            return response;
        }

        public async Task<BookingResponseDto> CreateHotelBookingAsync(CreateHotelBookingDto dto)
        {
            if (dto.BookingDate < DateTime.UtcNow)
                throw new Exception("Booking date must be in the future");

            var tourist = await _userManager.FindByEmailAsync(dto.TouristEmail);
            if (tourist == null || !await _userManager.IsInRoleAsync(tourist, Role.Tourist.ToString()))
                throw new Exception("Invalid tourist email");

            var hotel = await _context.Hotels.FindAsync(dto.HotelID);
            if (hotel == null)
                throw new Exception("Invalid hotel ID");

            var room = await _context.Rooms.FindAsync(dto.RoomID);
            if (room == null || room.HotelID != hotel.HotelID || !room.IsAvailable)
                throw new Exception("Invalid or unavailable room");

            var booking = new Booking
            {
                BookingID = Guid.NewGuid().ToString(),
                UserID = tourist.Id,
                HotelID = hotel.HotelID,
                RoomID = room.RoomID,
                BookingDate = dto.BookingDate,
                TotalPrice = dto.TotalPrice,
                Status = "Pending"
            };

            await _bookingRepository.AddAsync(booking);
            return await MapToResponseDto(booking);
        }

        public async Task<BookingResponseDto> CreateTourGuideBookingAsync(CreateTourGuideBookingDto dto)
        {
            if (dto.BookingDate < DateTime.UtcNow)
                throw new Exception("Booking date must be in the future");

            var tourist = await _userManager.FindByEmailAsync(dto.TouristEmail);
            if (tourist == null || !await _userManager.IsInRoleAsync(tourist, Role.Tourist.ToString()))
                throw new Exception("Invalid tourist email");

            var tourGuide = await _context.TourGuides.FindAsync(dto.TourGuideID);
            if (tourGuide == null)
                throw new Exception("Invalid tour guide ID");

            var booking = new Booking
            {
                BookingID = Guid.NewGuid().ToString(),
                UserID = tourist.Id,
                GuideID = tourGuide.GuideID,
                BookingDate = dto.BookingDate,
                TotalPrice = dto.TotalPrice,
                Status = "Pending"
            };

            await _bookingRepository.AddAsync(booking);
            return await MapToResponseDto(booking);
        }

        public async Task<BookingResponseDto> CreatePackageBookingAsync(CreatePackageBookingDto dto)
        {
            if (dto.BookingDate < DateTime.UtcNow)
                throw new Exception("Booking date must be in the future");

            var tourist = await _userManager.FindByEmailAsync(dto.TouristEmail);
            if (tourist == null || !await _userManager.IsInRoleAsync(tourist, Role.Tourist.ToString()))
                throw new Exception("Invalid tourist email");

            var package = await _context.TourPackages.FindAsync(dto.PackageID);
            if (package == null)
                throw new Exception("Invalid tour package ID");
            if (dto.BookingDate < package.StartDate || dto.BookingDate > package.EndDate)
                throw new Exception("Booking date must be within tour package dates");

            var booking = new Booking
            {
                BookingID = Guid.NewGuid().ToString(),
                UserID = tourist.Id,
                PackageID = package.PackageID,
                BookingDate = dto.BookingDate,
                TotalPrice = dto.TotalPrice,
                Status = "Pending"
            };

            await _bookingRepository.AddAsync(booking);
            return await MapToResponseDto(booking);
        }
    }
}
