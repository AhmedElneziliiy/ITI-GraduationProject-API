using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.DestinationDTOs;
using Models.DTOs.TourPackagesDTOs;

namespace Utility.Services.IService
{
    public interface ITourPackageService
    {
        Task<TourPackageResponseDto> CreateTourPackageAsync(CreateTourPackageDto dto);
        Task<TourPackageResponseDto> GetTourPackageByIdAsync(string packageId);
        Task<IEnumerable<TourPackageResponseDto>> GetAllTourPackagesAsync();
        Task<IEnumerable<TourPackageResponseDto>> GetTourPackagesByCompanyIdAsync(string companyId);
        Task<IEnumerable<DestinationResponseDto>> GetDestinationsByPackageIdAsync(string packageId);
        Task<TourPackageResponseDto> UpdateTourPackageAsync(string packageId, UpdateTourPackageDto dto);
        Task<bool> DeleteTourPackageAsync(string packageId);
    }
}
