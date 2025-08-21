using DataAccess.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models.DTOs.TourGuideDTOs;
using Models.DTOs.TourPackagesDTOs;
using Utility.Services.IService;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly EgyptTripDbContext _context;
        private readonly IHotelService _hotelService;
        private readonly ITourGuideService _tourGuideService;
        private readonly ITourPackageService _tourPackageService;
        public SearchController(EgyptTripDbContext context,IHotelService hotelService, ITourGuideService tourGuideService, ITourPackageService tourPackageService)
        {
            _context = context;
            _hotelService = hotelService;
            _tourGuideService = tourGuideService;
            _tourPackageService = tourPackageService;
        }

        [HttpGet("destination")]
        public async Task<IActionResult> SearchByDestination([FromQuery] string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
            {
                return BadRequest("Destination parameter is required.");
            }
            
            var normalizedDestination = destination.Trim().ToLower();

            #region HotelRooms
            var hotels = await _context.Hotels
     .ToListAsync(); // Get all hotels in memory (consider database-level filtering for performance)

            var filteredHotels = hotels
                .Where(h =>
                {
                    // Handle null or empty address
                    if (string.IsNullOrWhiteSpace(h.Address) || string.IsNullOrWhiteSpace(normalizedDestination))
                        return false;

                    // Split address by comma, trim, and convert to lowercase
                    var parts = h.Address.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(p => p.Trim().ToLower())
                                .ToList();

                    // Check if any part contains the normalized destination (partial match)
                    return parts.Any(p => p.Contains(normalizedDestination, StringComparison.OrdinalIgnoreCase));
                })
                .Select(h => new
                {
                    h.HotelID,
                    h.HotelName,
                    h.Address,
                    h.Description,
                    h.Rating,
                    h.ContactEmail,
                    h.ContactPhone
                })
                .ToList();

            // Get hotel IDs and fetch rooms
            var hotelIds = filteredHotels.Select(h => h.HotelID).ToList();
            var hotelRoomsTasks = hotelIds.Select(id => _hotelService.GetHotelRoomsAsync(id)).ToList();
            var hotelRoomsResults = await Task.WhenAll(hotelRoomsTasks);
            #endregion





            // Filter TourGuides: Split AreasCovered and check for destination
            var tourGuides = await _context.TourGuides
              .ToListAsync();
                
            //return tg ids
            var filteredTourGuides = tourGuides
             .Where(tg => tg.AreasCovered.Split(',')
                 .Select(a => a.Trim().ToLower())
                 .Contains(normalizedDestination))
             .Select(t=>t.GuideID)
             .ToList();
            // Get TourGuide details
            var resultTG = new List<TourGuideResponseDto>();
            foreach (var item in filteredTourGuides)
            {
                resultTG.Add(await _tourGuideService.GetTourGuide(item));
            }





            // Filter TourPackages: Join with PackageDestinations and Destinations
            var tourPackages = await _context.TourPackages
                .Join(_context.PackageDestinations,
                    tp => tp.PackageID,
                    pd => pd.PackageID,
                    (tp, pd) => new { TourPackage = tp, pd.DestinationID })
                .Join(_context.Destinations,
                    tp_pd => tp_pd.DestinationID,
                    d => d.DestinationID,
                    (tp_pd, d) => new { tp_pd.TourPackage, DestinationName = d.Name })
                .Where(tpd => tpd.DestinationName.ToLower() == normalizedDestination)
                .Select(tpd => new
                {
                    tpd.TourPackage.PackageID,
                    tpd.TourPackage.PackageName,
                    tpd.TourPackage.Description,
                    tpd.TourPackage.Price,
                    tpd.TourPackage.DurationDays,
                    tpd.TourPackage.StartDate,
                    tpd.TourPackage.EndDate
                })
                .Distinct()
                .ToListAsync();
             
            var resultTP= new List<TourPackageResponseDto>();
            foreach(var item in tourPackages)
            {
                resultTP.Add(await _tourPackageService.GetTourPackageByIdAsync(item.PackageID));
            }
            // Combine results


            
            var result = new
            {
                HotelsRooms = hotelRoomsResults,
                TourGuides = resultTG,
                TourPackages = resultTP
            };

            return Ok(result);

        }
    }
}
