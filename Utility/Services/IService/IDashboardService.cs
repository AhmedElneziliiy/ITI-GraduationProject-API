using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.DashboardDTOs;

namespace Utility.Services.IService
{
    public interface IDashboardService
    {
        //method to get all Users actual (ids)
        Task<List<(string UserID, string EntityID, string EntityType)>> GetAllUserIdsAsync();
        Task<TouristDashboardDto> GetTouristDashboardAsync(string userId);
        Task<HotelDashboardDto> GetHotelDashboardAsync(string userId);
        Task<TourismCompanyDashboardDto> GetTourismCompanyDashboardAsync(string userId);
        Task<TourGuideDashboardDto> GetTourGuideDashboardAsync(string userId);
        Task<AdminDashboardDto> GetAdminDashboardAsync();
        Task UpdateProfileAsync(string userId, UpdateProfileDto dto);
    }
}

