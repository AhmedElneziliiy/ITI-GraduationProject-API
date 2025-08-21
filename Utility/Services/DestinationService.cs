using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Models.DTOs.DestinationDTOs;
using Models.Entities;
using Utility.Services.IService;

namespace Utility.Services
{
    public class DestinationService : IDestinationService
    {
        private readonly IDestinationRepository _destinationRepository;
        private readonly IMapper _mapper;
        private readonly EgyptTripDbContext _context;

        public DestinationService(
            IDestinationRepository destinationRepository,
            IMapper mapper,
            EgyptTripDbContext context)
        {
            _destinationRepository = destinationRepository;
            _mapper = mapper;
            _context = context;
        }

        public async Task<DestinationResponseDto> CreateDestinationAsync(CreateDestinationDto dto)
        {
            var destination = _mapper.Map<Destination>(dto);
            destination.DestinationID = Guid.NewGuid().ToString();
            await _destinationRepository.AddDestinationAsync(destination);
            return _mapper.Map<DestinationResponseDto>(destination);
        }

        public async Task<DestinationResponseDto> GetDestinationByIdAsync(string destinationId)
        {
            var destination = await _destinationRepository.GetDestinationByIdAsync(destinationId);
            return _mapper.Map<DestinationResponseDto>(destination);
        }

        public async Task<IEnumerable<DestinationResponseDto>> GetAllDestinationsAsync()
        {
            var destinations = await _destinationRepository.GetAllDestinationsAsync();
            return _mapper.Map<IEnumerable<DestinationResponseDto>>(destinations);
        }

        public async Task<DestinationResponseDto> UpdateDestinationAsync(string destinationId, UpdateDestinationDto dto)
        {
            var destination = await _destinationRepository.GetDestinationByIdAsync(destinationId);
            if (destination == null)
                return null;

            _mapper.Map(dto, destination);
            await _destinationRepository.UpdateDestinationAsync(destination);
            return _mapper.Map<DestinationResponseDto>(destination);
        }

        public async Task<bool> DeleteDestinationAsync(string destinationId)
        {
            var destination = await _destinationRepository.GetDestinationByIdAsync(destinationId);
            if (destination == null)
                return false;

            if (await _context.PackageDestinations.AnyAsync(pd => pd.DestinationID == destinationId))
                throw new Exception("Cannot delete destination with associated tour packages");

            await _destinationRepository.DeleteDestinationAsync(destinationId);
            return true;
        }

        public async Task<IEnumerable<DestinationResponseDto>> GetDestinationsByPackageIdAsync(string packageId)
        {
            var destinations = await _destinationRepository.GetDestinationsByPackageIdAsync(packageId);
            return _mapper.Map<IEnumerable<DestinationResponseDto>>(destinations);
        }

        public async Task AddPackageDestinationsAsync(IEnumerable<PackageDestinations> packageDestinations)
        {
            await _destinationRepository.AddPackageDestinationsAsync(packageDestinations);
        }
    }
}
