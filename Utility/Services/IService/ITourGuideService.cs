using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.HotelsDTOs;
using Models.DTOs.TourGuideDTOs;

namespace Utility.Services.IService
{
    public interface ITourGuideService
    {
        Task<IEnumerable<TourGuideResponseDto>> GetAllTourGuidesAsync();
        Task<TourGuideResponseDto> GetTourGuide(string tourGuideId);
        Task<TourGuideResponseDto> UpdateTourGuideAsync(string tourGuideId, UpdateTourGuideDto dto);
        Task DeleteTourGuideAsync(string tourGuideId);
    }
}
