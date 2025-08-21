using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.BookingDTOs;
using Models.DTOs.HotelsDTOs;
using Models.DTOs.ReviewsDTOs;
using Models.DTOs.TourGuideDTOs;
using Models.DTOs.TourPackagesDTOs;

namespace Models.DTOs.DashboardDTOs
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalBookings { get; set; }
        public int TotalReviews { get; set; }
        public decimal profit { get; set; }
        public IEnumerable<BookingResponseDto> RecentBookings { get; set; } = new List<BookingResponseDto>();
        public IEnumerable<ReviewResponseDto> RecentReviews { get; set; } = new List<ReviewResponseDto>();

        public IEnumerable<HotelResponseDto> TopHotels { get; set; } = new List<HotelResponseDto>();
        public IEnumerable<TourPackageResponseDto> TopTourPackages { get; set; } = new List<TourPackageResponseDto>();
        public IEnumerable<TourGuideResponseDto> TopTourGuides { get; set; } = new List<TourGuideResponseDto>();
    }
}
