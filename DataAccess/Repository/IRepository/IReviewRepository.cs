using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.Entities;

namespace DataAccess.Repository.IRepository
{
    public interface IReviewRepository
    {
        Task AddReviewAsync(Review review);
        Task<Review> GetReviewByIdAsync(string reviewId);
        Task<IEnumerable<Review>> GetAllReviewsAsync();
        Task<IEnumerable<Review>> GetReviewsByHotelIdAsync(string hotelId);
        Task<IEnumerable<Review>> GetReviewsByPackageIdAsync(string packageId);
        Task<IEnumerable<Review>> GetReviewsByGuideIdAsync(string guideId);
        Task UpdateReviewAsync(Review review);
        Task DeleteReviewAsync(string reviewId);
    }
}
