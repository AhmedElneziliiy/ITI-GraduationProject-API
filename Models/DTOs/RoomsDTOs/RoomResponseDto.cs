using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.RoomsDTOs
{
    public class RoomResponseDto
    {
        public string RoomId { get; set; } = string.Empty;
        public string HotelId { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public List<string> PhotoUrls { get; set; } = new List<string>();
    }
}
