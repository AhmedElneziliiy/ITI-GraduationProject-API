using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.BookingDTOs;
using Models.DTOs.ReviewsDTOs;
using Models.DTOs.TourGuideDTOs;

namespace Models.DTOs.DashboardDTOs
{
    public class TourGuideDashboardDto
    {
        public TourGuideResponseDto TourGuide { get; set; } = new TourGuideResponseDto();
        public IEnumerable<BookingResponseDto> Bookings { get; set; } = new List<BookingResponseDto>();
        public IEnumerable<ReviewResponseDto> Reviews { get; set; } = new List<ReviewResponseDto>();
        public double AverageRating { get; set; }
    }

}
