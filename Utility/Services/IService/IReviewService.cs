using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.ReviewsDTOs;

namespace Utility.Services.IService
{
    public interface IReviewService
    {
        Task<ReviewResponseDto> CreateHotelReviewAsync(CreateHotelReviewDto dto);
        Task<ReviewResponseDto> CreatePackageReviewAsync(CreatePackageReviewDto dto);
        Task<ReviewResponseDto> CreateGuideReviewAsync(CreateGuideReviewDto dto);
        Task<ReviewResponseDto> GetReviewByIdAsync(string reviewId);
        Task<IEnumerable<ReviewResponseDto>> GetAllReviewsAsync();
        Task<IEnumerable<ReviewResponseDto>> GetReviewsByHotelIdAsync(string hotelId);
        Task<IEnumerable<ReviewResponseDto>> GetReviewsByPackageIdAsync(string packageId);
        Task<IEnumerable<ReviewResponseDto>> GetReviewsByGuideIdAsync(string guideId);
        Task<ReviewResponseDto> UpdateReviewAsync(string reviewId, UpdateReviewDto dto);
        Task<bool> DeleteReviewAsync(string reviewId);
    }
}
