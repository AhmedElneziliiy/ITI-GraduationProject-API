using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.BookingDTOs
{
    public class BookingResponseDto
    {
        public string BookingID { get; set; } = string.Empty;
        public string TouristEmail { get; set; } = string.Empty;
        public string? TourGuideName { get; set; }
        public string? HotelName { get; set; }
        public string? RoomType { get; set; }
        public string? PackageName { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
