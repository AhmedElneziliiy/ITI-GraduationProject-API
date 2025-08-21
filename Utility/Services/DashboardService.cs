using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.DTOs.DashboardDTOs;
using Models.Entities;
using Utility.Services.IService;

namespace Utility.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IHotelService _hotelService;
        private readonly IBookingService _bookingService;
        private readonly IReviewService _reviewService;
        private readonly ITourPackageService _tourPackageService;
        private readonly ITourGuideService _tourGuideService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly EgyptTripDbContext _context;
        private readonly IBookingRepository _bookingRepository;

        public DashboardService(
            IHotelService hotelService, IBookingService bookingService, IReviewService reviewService, ITourPackageService tourPackageService,
            ITourGuideService tourGuideService, UserManager<ApplicationUser> userManager, IMapper mapper, EgyptTripDbContext context
            ,IBookingRepository bookingRepository)
        {
            _hotelService = hotelService;
            _bookingService = bookingService;
            _reviewService = reviewService;
            _tourPackageService = tourPackageService;
            _tourGuideService = tourGuideService;
            _userManager = userManager;
            _mapper = mapper;
            _context = context;
            _bookingRepository = bookingRepository;
        }

        public async Task<TouristDashboardDto> GetTouristDashboardAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Tourist"))
                throw new Exception("User not found or not a Tourist");

            var bookings = await _bookingService.GetBookingsByTouristAsync(user.Email);
            var reviews = await _reviewService.GetAllReviewsAsync();
            var userReviews = reviews.Where(r => r.UserId == userId).ToList();

            return new TouristDashboardDto
            {
                UserID = userId,
                Email = user.Email,
                Name = $"{user.FirstName} {user.LastName}".Trim(),
                Bookings = bookings,
                Reviews = userReviews
            };
        }

        public async Task<HotelDashboardDto> GetHotelDashboardAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Hotel"))
                throw new Exception("User not found or not a Hotel");

            var hotels = await _hotelService.GetHotelsByUserAsync(userId);
            var hotel = hotels.FirstOrDefault();
            if (hotel == null)
                throw new Exception("No hotel associated with this user");

            var rooms = await _hotelService.GetHotelRoomsAsync(hotel.HotelID);
            var bookings = await _bookingService.GetBookingsByProviderAsync(user.Email);
            var reviews = await _reviewService.GetReviewsByHotelIdAsync(hotel.HotelID);
            var averageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;

            return new HotelDashboardDto
            {
                Hotel = hotel,
                Rooms = rooms,
                Bookings = bookings,
                Reviews = reviews,
                AverageRating = averageRating
            };
        }

        public async Task<TourismCompanyDashboardDto> GetTourismCompanyDashboardAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !await _userManager.IsInRoleAsync(user, "TourismCompany"))
                throw new Exception("User not found or not a TourismCompany");

            var company = await _context.TourismCompanies.FirstOrDefaultAsync(c => c.UserID == userId);
            if (company == null)
                throw new Exception("No tourism company associated with this user");

            var tourPackages = await _tourPackageService.GetTourPackagesByCompanyIdAsync(company.CompanyID);
            var packageIds = tourPackages.Select(p => p.PackageId).ToList();
            var bookings = await _bookingService.GetBookingsByProviderAsync(user.Email);
            var reviews = await _reviewService.GetAllReviewsAsync();
            var packageReviews = reviews.Where(r => packageIds.Contains(r.PackageId ?? "")).ToList();
            var averageRating = packageReviews.Any() ? packageReviews.Average(r => r.Rating) : 0;

            return new TourismCompanyDashboardDto
            {
                CompanyID = company.CompanyID,
                CompanyName = company.CompanyName,
                TourPackages = tourPackages,
                Bookings = bookings,
                Reviews = packageReviews,
                AverageRating = averageRating
            };
        }

        public async Task<TourGuideDashboardDto> GetTourGuideDashboardAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !await _userManager.IsInRoleAsync(user, "TourGuide"))
                throw new Exception("User not found or not a TourGuide");

            //var tourGuide = (await _tourGuideService.GetAllTourGuidesAsync())
            //    .FirstOrDefault(g => g.GuideID == (await _context.TourGuides.FirstOrDefaultAsync(t => t.UserID == userId))?.GuideID);
            var tourGuideEntity = await _context.TourGuides.FirstOrDefaultAsync(t => t.UserID == userId);
            var tourGuide = (await _tourGuideService.GetAllTourGuidesAsync())
                .FirstOrDefault(g => g.GuideID == tourGuideEntity?.GuideID);
           
            if (tourGuide == null)
                throw new Exception("No tour guide associated with this user");

            var bookings = await _bookingService.GetBookingsByProviderAsync(user.Email);
            var reviews = await _reviewService.GetReviewsByGuideIdAsync(tourGuide.GuideID);
            var averageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;

            return new TourGuideDashboardDto
            {
                TourGuide = tourGuide,
                Bookings = bookings,
                Reviews = reviews,
                AverageRating = averageRating
            };
        }

        public async Task<AdminDashboardDto> GetAdminDashboardAsync()
        {
            var totalUsers = await _context.Users.FromSqlRaw("SELECT * FROM security.Users").CountAsync();
            var totalBookings = await _context.Bookings.CountAsync();
            var totalReviews = await _context.Reviews.CountAsync();
            var recentBookings = (await _bookingService.GetBookingsByStatusAsync("Pending"))
                .OrderByDescending(b => b.BookingDate)
                .Take(5);
            var recentReviews = (await _reviewService.GetAllReviewsAsync())
                .OrderByDescending(r => r.ReviewDate);
                //.Take(5);
            
            var allBookingsProfit = await _bookingRepository.GetTotalPricesAsync();
            

            // Compute top hotels
            var hotels = await _hotelService.GetAllHotelsAsync();
            var hotelRatings = new List<(string HotelID, double AverageRating)>();
            foreach (var hotel in hotels)
            {
                var reviews = await _reviewService.GetReviewsByHotelIdAsync(hotel.HotelID);
                var avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
                hotelRatings.Add((hotel.HotelID, avgRating));
            }
            var topHotelRatings = hotelRatings
                .Where(r => r.AverageRating > 0)
                .OrderByDescending(r => r.AverageRating)
                .Take(3)
                .ToList();
            var topHotels = hotels
                .Where(h => topHotelRatings.Any(r => r.HotelID == h.HotelID))
                .ToList();

            // Compute top tour packages
            var tourPackages = await _tourPackageService.GetAllTourPackagesAsync();
            var packageRatings = new List<(string PackageId, double AverageRating)>();
            foreach (var package in tourPackages)
            {
                var reviews = await _reviewService.GetReviewsByPackageIdAsync(package.PackageId);
                var avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
                packageRatings.Add((package.PackageId, avgRating));
            }
            var topPackageRatings = packageRatings
                .Where(r => r.AverageRating > 0)
                .OrderByDescending(r => r.AverageRating)
                .Take(3)
                .ToList();
            var topTourPackages = tourPackages
                .Where(p => topPackageRatings.Any(r => r.PackageId == p.PackageId))
                .ToList();

            // Compute top tour guides
            var tourGuides = await _tourGuideService.GetAllTourGuidesAsync();
            var guideRatings = new List<(string GuideID, double AverageRating)>();
            foreach (var guide in tourGuides)
            {
                var reviews = await _reviewService.GetReviewsByGuideIdAsync(guide.GuideID);
                var avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
                guideRatings.Add((guide.GuideID, avgRating));
            }
            var topGuideRatings = guideRatings
                .Where(r => r.AverageRating > 0)
                .OrderByDescending(r => r.AverageRating)
                .Take(3)
                .ToList();
            var topTourGuides = tourGuides
                .Where(g => topGuideRatings.Any(r => r.GuideID == g.GuideID))
                .ToList();

            return new AdminDashboardDto
            {
                profit = allBookingsProfit*0.10m,
                TotalUsers = totalUsers,
                TotalBookings = totalBookings,
                TotalReviews = totalReviews,
                RecentBookings = recentBookings,
                RecentReviews = recentReviews,
                //TopHotels = topHotels,
                TopHotels = hotels,
                //TopTourPackages = topTourPackages,
                TopTourPackages = tourPackages,
                //TopTourGuides = topTourGuides
                TopTourGuides = tourGuides
            };
        }

        public async Task UpdateProfileAsync(string userId, UpdateProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.PhoneNumber = dto.PhoneNumber;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exception("Failed to update profile: " + string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        public async Task<List<(string UserID, string EntityID, string EntityType)>> GetAllUserIdsAsync()
        {
            var hotelIds = await _context.Hotels
         .Select(h => new { h.HotelID, h.UserID })
         .ToListAsync();
            var tourismCompanyIds = await _context.TourismCompanies
                .Select(c => new { c.CompanyID, c.UserID })
                .ToListAsync();
            var tourGuideIds = await _context.TourGuides
                .Select(g => new { g.GuideID, g.UserID })
                .ToListAsync();

            // Combine into a single list with entity type
            var combined = new List<(string UserID, string EntityID, string EntityType)>();

            combined.AddRange(hotelIds.Select(h => (h.UserID, h.HotelID, "Hotel")));
            combined.AddRange(tourismCompanyIds.Select(c => (c.UserID, c.CompanyID, "TourismCompany")));
            combined.AddRange(tourGuideIds.Select(g => (g.UserID, g.GuideID, "TourGuide")));

            return combined;

        }
    }
}