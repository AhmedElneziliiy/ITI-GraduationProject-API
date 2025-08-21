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
    public class ReviewRepository : IReviewRepository
    {
        private readonly EgyptTripDbContext _context;

        public ReviewRepository(EgyptTripDbContext context)
        {
            _context = context;
        }

        public async Task AddReviewAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }

        public async Task<Review> GetReviewByIdAsync(string reviewId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .Include(r => r.TourPackage)
                .Include(r => r.TourGuide)
                .FirstOrDefaultAsync(r => r.ReviewID == reviewId);
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .Include(r => r.TourPackage)
                .Include(r => r.TourGuide)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetReviewsByHotelIdAsync(string hotelId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .Include(r => r.TourPackage)
                .Include(r => r.TourGuide)
                .Where(r => r.HotelID == hotelId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetReviewsByPackageIdAsync(string packageId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .Include(r => r.TourPackage)
                .Include(r => r.TourGuide)
                .Where(r => r.PackageID == packageId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetReviewsByGuideIdAsync(string guideId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .Include(r => r.TourPackage)
                .Include(r => r.TourGuide)
                .Where(r => r.GuideID == guideId)
                .ToListAsync();
        }

        public async Task UpdateReviewAsync(Review review)
        {
            _context.Reviews.Update(review);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteReviewAsync(string reviewId)
        {
            var review = await _context.Reviews.FindAsync(reviewId);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
            }
        }
    }
}
