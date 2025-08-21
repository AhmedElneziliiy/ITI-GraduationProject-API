using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.BookingDTOs;
using Models.DTOs.HotelsDTOs;
using Models.DTOs.ReviewsDTOs;
using Models.DTOs.RoomsDTOs;

namespace Models.DTOs.DashboardDTOs
{
    public class HotelDashboardDto
    {
        public HotelResponseDto Hotel { get; set; } = new HotelResponseDto();
        public IEnumerable<RoomResponseDto> Rooms { get; set; } = new List<RoomResponseDto>();
        public IEnumerable<BookingResponseDto> Bookings { get; set; } = new List<BookingResponseDto>();
        public IEnumerable<ReviewResponseDto> Reviews { get; set; } = new List<ReviewResponseDto>();
        public double AverageRating { get; set; }
    }
}
