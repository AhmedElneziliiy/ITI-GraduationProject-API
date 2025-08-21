using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.DTOs.ReviewsDTOs;
using Models.Entities;
using Utility.Services.IService;

namespace Utility.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly EgyptTripDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReviewService(
            IReviewRepository reviewRepository,
            UserManager<ApplicationUser> userManager,
            IMapper mapper,
            EgyptTripDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _reviewRepository = reviewRepository;
            _userManager = userManager;
            _mapper = mapper;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ReviewResponseDto> CreateHotelReviewAsync(CreateHotelReviewDto dto)
        {
            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Tourist"))
                throw new Exception("User not found or not a Tourist");

            var hotel = await _context.Hotels.FindAsync(dto.HotelId);
            if (hotel == null)
                throw new Exception("Hotel not found");
            if (!await _context.Bookings.AnyAsync(b => b.UserID == user.Id && b.HotelID == dto.HotelId))
                throw new Exception("User has no booking for this hotel");

            var review = new Review
            {
                ReviewID = Guid.NewGuid().ToString(),
                UserID = user.Id,
                HotelID = dto.HotelId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                ReviewDate = DateTime.UtcNow
            };

            await _reviewRepository.AddReviewAsync(review);
            var response = _mapper.Map<ReviewResponseDto>(review);
            response.UserEmail = user.Email;
            response.HotelName = hotel.HotelName;
            return response;
        }

        public async Task<ReviewResponseDto> CreatePackageReviewAsync(CreatePackageReviewDto dto)
        {
            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Tourist"))
                throw new Exception("User not found or not a Tourist");

            var package = await _context.TourPackages.FindAsync(dto.PackageId);
            if (package == null)
                throw new Exception("Tour package not found");
            if (!await _context.Bookings.AnyAsync(b => b.UserID == user.Id && b.PackageID == dto.PackageId))
                throw new Exception("User has no booking for this tour package");

            var review = new Review
            {
                ReviewID = Guid.NewGuid().ToString(),
                UserID = user.Id,
                PackageID = dto.PackageId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                ReviewDate = DateTime.UtcNow
            };

            await _reviewRepository.AddReviewAsync(review);
            var response = _mapper.Map<ReviewResponseDto>(review);
            response.UserEmail = user.Email;
            response.PackageName = package.PackageName;
            return response;
        }

        public async Task<ReviewResponseDto> CreateGuideReviewAsync(CreateGuideReviewDto dto)
        {
            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Tourist"))
                throw new Exception("User not found or not a Tourist");

            var guide = await _context.TourGuides.FindAsync(dto.GuideId);
            if (guide == null)
                throw new Exception("Tour guide not found");
            if (!await _context.Bookings.AnyAsync(b => b.UserID == user.Id && b.GuideID == dto.GuideId))
                throw new Exception("User has no booking with this tour guide");

            var review = new Review
            {
                ReviewID = Guid.NewGuid().ToString(),
                UserID = user.Id,
                GuideID = dto.GuideId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                ReviewDate = DateTime.UtcNow
            };

            await _reviewRepository.AddReviewAsync(review);
            var response = _mapper.Map<ReviewResponseDto>(review);
            response.UserEmail = user.Email;
            response.GuideName = guide.GuideName;
            return response;
        }

        public async Task<ReviewResponseDto> GetReviewByIdAsync(string reviewId)
        {
            var review = await _reviewRepository.GetReviewByIdAsync(reviewId);
            if (review == null)
                return null;

            var response = _mapper.Map<ReviewResponseDto>(review);
            response.UserEmail = review.User?.Email;
            response.HotelName = review.Hotel?.HotelName;
            response.PackageName = review.TourPackage?.PackageName;
            response.GuideName = review.TourGuide?.GuideName;
            return response;
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewRepository.GetAllReviewsAsync();
            var responses = _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
            foreach (var response in responses)
            {
                var user = await _context.Users.FindAsync(response.UserId);
                response.UserEmail = user?.Email;
                if (response.HotelId != null)
                    response.HotelName = (await _context.Hotels.FindAsync(response.HotelId))?.HotelName;
                if (response.PackageId != null)
                    response.PackageName = (await _context.TourPackages.FindAsync(response.PackageId))?.PackageName;
                if (response.GuideId != null)
                    response.GuideName = (await _context.TourGuides.FindAsync(response.GuideId))?.GuideName;
            }
            return responses;
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetReviewsByHotelIdAsync(string hotelId)
        {
            if (!await _context.Hotels.AnyAsync(h => h.HotelID == hotelId))
                throw new Exception("Hotel not found");

            var reviews = await _reviewRepository.GetReviewsByHotelIdAsync(hotelId);
            var responses = _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
            var hotel = await _context.Hotels.FindAsync(hotelId);
            foreach (var response in responses)
            {
                var user = await _context.Users.FindAsync(response.UserId);
                response.UserEmail = user?.Email;
                response.HotelName = hotel?.HotelName;
            }
            return responses;
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetReviewsByPackageIdAsync(string packageId)
        {
            if (!await _context.TourPackages.AnyAsync(p => p.PackageID == packageId))
                throw new Exception("Tour package not found");

            var reviews = await _reviewRepository.GetReviewsByPackageIdAsync(packageId);
            var responses = _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
            var package = await _context.TourPackages.FindAsync(packageId);
            foreach (var response in responses)
            {
                var user = await _context.Users.FindAsync(response.UserId);
                response.UserEmail = user?.Email;
                response.PackageName = package?.PackageName;
            }
            return responses;
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetReviewsByGuideIdAsync(string guideId)
        {
            if (!await _context.TourGuides.AnyAsync(g => g.GuideID == guideId))
                throw new Exception("Tour guide not found");

            var reviews = await _reviewRepository.GetReviewsByGuideIdAsync(guideId);
            var responses = _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
            var guide = await _context.TourGuides.FindAsync(guideId);
            foreach (var response in responses)
            {
                var user = await _context.Users.FindAsync(response.UserId);
                response.UserEmail = user?.Email;
                response.GuideName = guide?.GuideName;
            }
            return responses;
        }

        public async Task<ReviewResponseDto> UpdateReviewAsync(string reviewId, UpdateReviewDto dto)
        {
            var review = await _reviewRepository.GetReviewByIdAsync(reviewId);
            if (review == null)
                return null;

            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || (review.UserID != user.Id && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized to update review");

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.ReviewDate = DateTime.UtcNow;

            await _reviewRepository.UpdateReviewAsync(review);
            var response = _mapper.Map<ReviewResponseDto>(review);
            response.UserEmail = user.Email;
            response.HotelName = review.Hotel?.HotelName;
            response.PackageName = review.TourPackage?.PackageName;
            response.GuideName = review.TourGuide?.GuideName;
            return response;
        }

        public async Task<bool> DeleteReviewAsync(string reviewId)
        {
            var review = await _reviewRepository.GetReviewByIdAsync(reviewId);
            if (review == null)
                return false;

            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Admin"))
                throw new Exception("User not authorized to delete review");

            await _reviewRepository.DeleteReviewAsync(reviewId);
            return true;
        }
    }
}
