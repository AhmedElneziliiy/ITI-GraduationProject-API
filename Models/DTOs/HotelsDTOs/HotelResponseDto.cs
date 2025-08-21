using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.HotelsDTOs
{
    public class HotelResponseDto
    {
        public string HotelID { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public bool IsVerified { get; set; }
        public List<string> PhotoUrls { get; set; } = new List<string>();
    }
}
