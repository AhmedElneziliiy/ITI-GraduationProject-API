using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.BookingDTOs;
using Models.DTOs.ReviewsDTOs;

namespace Models.DTOs.DashboardDTOs
{
    public class TouristDashboardDto
    {
        public string UserID { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public IEnumerable<BookingResponseDto> Bookings { get; set; } = new List<BookingResponseDto>();
        public IEnumerable<ReviewResponseDto> Reviews { get; set; } = new List<ReviewResponseDto>();
    }
}
