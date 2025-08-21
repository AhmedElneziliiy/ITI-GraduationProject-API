using AutoMapper;
using DataAccess.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.DTOs.TourGuideDTOs;
using Models.Entities;
using Utility.Services.IService;

namespace Utility.Services
{
    public class TourGuideService : ITourGuideService
    {
        private readonly IPhotoService _photoService;
        private readonly IMapper _mapper;
        private readonly EgyptTripDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TourGuideService(
            EgyptTripDbContext context, UserManager<ApplicationUser> userManager, IMapper mapper,
            IPhotoService photoService ,IHttpContextAccessor httpContextAccessor
        )
        {
            _context = context;
            _userManager = userManager;
            _mapper = mapper;
            _photoService = photoService;
            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<IEnumerable<TourGuideResponseDto>> GetAllTourGuidesAsync()
        {
            var tourGuides = await _context.TourGuides
                .Include(tg => tg.Bookings)
                .Include(tg => tg.Reviews)
                .Include(tg => tg.Photos)
                .ToListAsync();
            var photos = await _context.Photos
             .Where(p => p.EntityType == "TourGuide")
             .Select(p => new { p.Url, p.EntityId })
             .ToListAsync();
           
            return tourGuides.Select(tg =>
            {
                var bookings = tg.Bookings ?? new List<Booking>();
                var reviews = tg.Reviews ?? new List<Review>();
                var totalBookings = bookings.Count(b => b.GuideID == tg.GuideID);
                var averageRating = reviews.Any(r => r.Rating > 0)
                    ? reviews.Where(r => r.Rating > 0).Average(r => (decimal)r.Rating)
                    : 0m;

                return new TourGuideResponseDto
                {
                    GuideID = tg.GuideID,
                    GuideName = tg.GuideName,
                    LicenseNumber = tg.LicenseNumber,
                    Languages = tg.Languages,
                    AreasCovered = tg.AreasCovered,
                    PricePerHour = tg.PricePerHour,
                    ContactEmail = tg.ContactEmail,
                    ContactPhone = tg.ContactPhone,
                    AverageRating = averageRating,
                    TotalBookings = totalBookings,
                    PhotoUrls = photos.Where(p => p.EntityId == tg.GuideID)
                    .Select(p => p.Url)
                    .ToList()
                };
            }).ToList();
        }

        public async Task<TourGuideResponseDto> GetTourGuide(string tourGuideId)
        {
            var tourGuide = await _context.TourGuides
              .Include(tg => tg.Bookings) // Include bookings for TotalBookings
              .Include(tg => tg.Reviews)  // Include reviews for AverageRating
              .Include(tg => tg.Photos)
              .FirstOrDefaultAsync(tg => tg.GuideID == tourGuideId);

            var photos = await _context.Photos
                .Where(p => p.EntityId == tourGuideId && p.EntityType == "TourGuide")
                .Select(p => p.Url)
                .ToListAsync();

            if (tourGuide == null)
                throw new Exception("Tour Guide not found");

            var bookings = tourGuide.Bookings ?? new List<Booking>();
            var reviews = tourGuide.Reviews ?? new List<Review>();
            var totalBookings = bookings.Count(b => b.GuideID == tourGuideId);
            var averageRating = reviews.Any(r => r.Rating > 0)
                ? reviews.Where(r => r.Rating > 0).Average(r => (decimal)r.Rating)
                : 0m;

            return new TourGuideResponseDto
            {
                GuideID = tourGuide.GuideID,
                GuideName = tourGuide.GuideName,
                LicenseNumber = tourGuide.LicenseNumber,
                Languages = tourGuide.Languages,
                AreasCovered = tourGuide.AreasCovered,
                PricePerHour = tourGuide.PricePerHour,
                ContactEmail = tourGuide.ContactEmail,
                ContactPhone = tourGuide.ContactPhone,
                AverageRating = averageRating,
                TotalBookings = totalBookings,
                PhotoUrls = photos
            };
        }

        public async Task<TourGuideResponseDto> UpdateTourGuideAsync(string tourGuideId, UpdateTourGuideDto dto)
        {
            var tourGuide = await _context.TourGuides
                            .Include(tg => tg.Photos)
                            .FirstOrDefaultAsync(tg => tg.GuideID == tourGuideId);
            if (tourGuide == null)
                throw new Exception("TourGuide not found");

            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || (!await _userManager.IsInRoleAsync(user, "TourGuide") && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized to update tour guide");

            //if (tourGuide.UserID != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
            //    throw new Exception("User not authorized for this tour guide");

            tourGuide.GuideName = dto.GuideName;
            tourGuide.LicenseNumber = dto.LicenseNumber;
            tourGuide.Languages = dto.Languages;
            tourGuide.AreasCovered = dto.AreasCovered;
            tourGuide.PricePerHour = dto.PricePerHour;
            tourGuide.ContactEmail = dto.ContactEmail;
            tourGuide.ContactPhone = dto.ContactPhone;

            // Handle photo uploads
            if (dto.Photos != null && dto.Photos.Any())
            {
                foreach (var photo in tourGuide.Photos.ToList())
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
                            EntityId = tourGuideId,
                            EntityType = "TourGuide"
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return await GetTourGuide(tourGuideId);
        }
        public async Task DeleteTourGuideAsync(string tourGuideId)
        {
            var tourGuide = await _context.TourGuides.FindAsync(tourGuideId);
            var user = await _userManager.FindByIdAsync(tourGuide.UserID);
            if (tourGuide == null)
                throw new Exception("Tour Guide not found");
          
            _context.TourGuides.Remove(tourGuide);
            await _userManager.DeleteAsync(user);
            await _context.SaveChangesAsync();
        }
    }
}
