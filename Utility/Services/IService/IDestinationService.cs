using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.DestinationDTOs;
using Models.Entities;

namespace Utility.Services.IService
{
    public interface IDestinationService
    {
        Task<DestinationResponseDto> CreateDestinationAsync(CreateDestinationDto dto);
        Task<DestinationResponseDto> GetDestinationByIdAsync(string destinationId);
        Task<IEnumerable<DestinationResponseDto>> GetAllDestinationsAsync();
        Task<DestinationResponseDto> UpdateDestinationAsync(string destinationId, UpdateDestinationDto dto);
        Task<bool> DeleteDestinationAsync(string destinationId);
        Task<IEnumerable<DestinationResponseDto>> GetDestinationsByPackageIdAsync(string packageId);
        Task AddPackageDestinationsAsync(IEnumerable<PackageDestinations> packageDestinations);
    }
}
