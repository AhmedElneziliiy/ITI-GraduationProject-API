using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.BookingDTOs;
using Models.DTOs.ReviewsDTOs;
using Models.DTOs.TourPackagesDTOs;

namespace Models.DTOs.DashboardDTOs
{
    public class TourismCompanyDashboardDto
    {
        public string CompanyID { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public IEnumerable<TourPackageResponseDto> TourPackages { get; set; } = new List<TourPackageResponseDto>();
        public IEnumerable<BookingResponseDto> Bookings { get; set; } = new List<BookingResponseDto>();
        public IEnumerable<ReviewResponseDto> Reviews { get; set; } = new List<ReviewResponseDto>();
        public double AverageRating { get; set; }
    }
}
