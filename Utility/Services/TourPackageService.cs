using AutoMapper;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.DTOs.DestinationDTOs;
using Models.DTOs.TourPackagesDTOs;
using Models.Entities;
using Utility.Services.IService;

namespace Utility.Services
{
    public class TourPackageService : ITourPackageService
    {
        private readonly ITourPackageRepository _tourPackageRepository;
        private readonly IDestinationRepository _destinationRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly EgyptTripDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPhotoService _photoService;

        public TourPackageService(
            ITourPackageRepository tourPackageRepository,
            IDestinationRepository destinationRepository,
            UserManager<ApplicationUser> userManager,
            IMapper mapper,
            EgyptTripDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IPhotoService photoService)
        {
            _tourPackageRepository = tourPackageRepository;
            _destinationRepository = destinationRepository;
            _userManager = userManager;
            _mapper = mapper;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _photoService = photoService;
        }

        public async Task<TourPackageResponseDto> CreateTourPackageAsync(CreateTourPackageDto dto)
        {
            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || !await _userManager.IsInRoleAsync(user, "TourismCompany"))
                throw new Exception("User not found or not a TourismCompany");

            var company = await _context.TourismCompanies.FirstOrDefaultAsync(c => c.UserID == user.Id);
            if (company == null)
                throw new Exception("Tourism company not found");

            var tourPackage = _mapper.Map<TourPackage>(dto);
            tourPackage.PackageID = Guid.NewGuid().ToString();
            tourPackage.CompanyID = company.CompanyID;

            await _tourPackageRepository.AddTourPackageAsync(tourPackage);
            await _context.SaveChangesAsync(); // Save package first
            
            // Handle photo uploads
            if (dto.Photos != null && dto.Photos.Any())
            {
                foreach (var photoFile in dto.Photos)
                {
                    var uploadResult = await _photoService.AddPhotoAsync(photoFile);
                    if (uploadResult.Error == null)
                    {
                        _context.Photos.Add(new Photo
                        {
                            Url = uploadResult.SecureUrl.ToString(),
                            PublicId = uploadResult.PublicId,
                            EntityId = tourPackage.PackageID,
                            EntityType = "TourPackage"
                        });
                    }
                }
                await _context.SaveChangesAsync();
            }
            if (dto.DestinationIds != null && dto.DestinationIds.Any())
            {
                var validDestinationIds = await _context.Destinations
                    .Where(d => dto.DestinationIds.Contains(d.DestinationID))
                    .Select(d => d.DestinationID)
                    .ToListAsync();

                var packageDestinations = validDestinationIds.Select(destinationId => new PackageDestinations
                {
                    PackageID = tourPackage.PackageID,
                    DestinationID = destinationId
                }).ToList();

                await _destinationRepository.AddPackageDestinationsAsync(packageDestinations);
            }

            var response = _mapper.Map<TourPackageResponseDto>(tourPackage);
            response.CompanyName = company.CompanyName;
            response.Destinations = (await _destinationRepository.GetDestinationsByPackageIdAsync(tourPackage.PackageID))
                .Select(d => _mapper.Map<DestinationResponseDto>(d))
                .ToList();


            var photos = await _context.Photos
             .Where(p => p.EntityId == tourPackage.PackageID && p.EntityType == "TourPackage")
             .Select(p => p.Url)
             .ToListAsync();
            response.PhotoUrls = photos;
            return response;
        }

        public async Task<TourPackageResponseDto> UpdateTourPackageAsync(string packageId, UpdateTourPackageDto dto)
        {
            var tourPackage = await _context.TourPackages
                .Include(tp => tp.Photos)
                .FirstOrDefaultAsync(tp => tp.PackageID == packageId);


            if (tourPackage == null)
                return null;

            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            if (user == null || (!await _userManager.IsInRoleAsync(user, "TourismCompany") && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized to update tour package");

              var company = await _context.TourismCompanies.FirstOrDefaultAsync(c => c.UserID == user.Id);
            if (company == null || (company.CompanyID != tourPackage.CompanyID && !await _userManager.IsInRoleAsync(user, "Admin")))
                throw new Exception("User not authorized for this tour package");

             _mapper.Map(dto, tourPackage);
            tourPackage.Photos = tourPackage.Photos ?? new List<Photo>(); // Ensure Photos is initialized
            // Handle photo uploads
            if (dto.Photos != null && dto.Photos.Any())
            {

                // Upload new photos
                foreach (var photoFile in dto.Photos)
                {
                    var uploadResult = await _photoService.AddPhotoAsync(photoFile);
                    if (uploadResult.Error == null)
                    {
                        var photo = new Photo
                        {
                            Url = uploadResult.SecureUrl.ToString(),
                            PublicId = uploadResult.PublicId,
                            EntityId = packageId,
                            EntityType = "TourPackage"
                        };
                        _context.Photos.Add(photo);
                        tourPackage.Photos.Add(photo); // Add to navigation property
                    }
                    else
                    {
                        throw new Exception($"Photo upload failed: {uploadResult.Error.Message}");
                    }
                }
            }

            await _tourPackageRepository.UpdateTourPackageAsync(tourPackage);

            // Update PackageDestinations
            await _destinationRepository.RemovePackageDestinationsByPackageIdAsync(packageId);
            if (dto.DestinationIds != null && dto.DestinationIds.Any())
            {
                var validDestinationIds = await _context.Destinations
                    .Where(d => dto.DestinationIds.Contains(d.DestinationID))
                    .Select(d => d.DestinationID)
                    .ToListAsync();

                var packageDestinations = validDestinationIds.Select(destinationId => new PackageDestinations
                {
                    PackageID = tourPackage.PackageID,
                    DestinationID = destinationId
                }).ToList();

                await _destinationRepository.AddPackageDestinationsAsync(packageDestinations);
            }

            await _context.SaveChangesAsync();

            var response = _mapper.Map<TourPackageResponseDto>(tourPackage);
            response.CompanyName = company?.CompanyName;
            response.Destinations = (await _destinationRepository.GetDestinationsByPackageIdAsync(packageId))
                .Select(d => _mapper.Map<DestinationResponseDto>(d))
                .ToList();
            response.PhotoUrls = tourPackage.Photos.Select(p => p.Url).ToList();
            return response;
        }
        public async Task<TourPackageResponseDto> GetTourPackageByIdAsync(string packageId)
        {
            var tourPackage = await _context.TourPackages
                .Include(tp => tp.Photos)
                .FirstOrDefaultAsync(tp => tp.PackageID == packageId);
            var photos = await _context.Photos
             .Where(p => p.EntityId == packageId && p.EntityType == "TourPackage")
             .Select(p => p.Url)
             .ToListAsync();
            if (tourPackage == null)
                return null;

            var response = _mapper.Map<TourPackageResponseDto>(tourPackage);
            var company = await _context.TourismCompanies.FirstOrDefaultAsync(c => c.CompanyID == tourPackage.CompanyID);
            response.CompanyName = company?.CompanyName;
            response.Destinations = (await _destinationRepository.GetDestinationsByPackageIdAsync(packageId))
                .Select(d => _mapper.Map<DestinationResponseDto>(d))
                .ToList();
            response.PhotoUrls = photos;
            return response;
        }

        public async Task<IEnumerable<TourPackageResponseDto>> GetAllTourPackagesAsync()
        {
            var tourPackages = await _context.TourPackages
                .Include(tp => tp.Photos)
                .ToListAsync();
            var photos = await _context.Photos
            .Where(p => p.EntityType == "TourPackage")
            .Select(p => new { p.Url, p.EntityId })
            .ToListAsync();
            var responses = _mapper.Map<IEnumerable<TourPackageResponseDto>>(tourPackages);
            foreach (var response in responses)
            {
                var company = await _context.TourismCompanies.FirstOrDefaultAsync(c => c.CompanyID == response.CompanyId);
                response.CompanyName = company?.CompanyName;
                response.Destinations = (await _destinationRepository.GetDestinationsByPackageIdAsync(response.PackageId))
                    .Select(d => _mapper.Map<DestinationResponseDto>(d))
                    .ToList();
                response.PhotoUrls = photos.Where(p => p.EntityId == response.PackageId)
                    .Select(p => p.Url)
                    .ToList();
            }
            return responses;
        }

        public async Task<IEnumerable<TourPackageResponseDto>> GetTourPackagesByCompanyIdAsync(string companyId)
        {
            var tourPackages = await _tourPackageRepository.GetTourPackagesByCompanyIdAsync(companyId);
            var responses = _mapper.Map<IEnumerable<TourPackageResponseDto>>(tourPackages);
            var company = await _context.TourismCompanies.FirstOrDefaultAsync(c => c.CompanyID == companyId);
            foreach (var response in responses)
            {
                response.CompanyName = company?.CompanyName;
                response.Destinations = (await _destinationRepository.GetDestinationsByPackageIdAsync(response.PackageId))
                    .Select(d => _mapper.Map<DestinationResponseDto>(d))
                    .ToList();
            }
            responses = responses.Select(r =>
            {
                r.PhotoUrls = _context.Photos
                    .Where(p => p.EntityId == r.PackageId && p.EntityType == "TourPackage")
                    .Select(p => p.Url)
                    .ToList();
                return r;
            });
            return responses;
        }

        public async Task<IEnumerable<DestinationResponseDto>> GetDestinationsByPackageIdAsync(string packageId)
        {
            return await _destinationRepository.GetDestinationsByPackageIdAsync(packageId)
                .ContinueWith(t => _mapper.Map<IEnumerable<DestinationResponseDto>>(t.Result));
        }


        public async Task<bool> DeleteTourPackageAsync(string packageId)
        {
            var tourPackage = await _tourPackageRepository.GetTourPackageByIdAsync(packageId);
            if (tourPackage == null)
                return false;

            if (await _context.Bookings.AnyAsync(b => b.PackageID == packageId))
                throw new Exception("Cannot delete tour package with associated bookings");

            await _destinationRepository.RemovePackageDestinationsByPackageIdAsync(packageId);
            await _tourPackageRepository.DeleteTourPackageAsync(packageId);
            return true;
        }
    }
}
