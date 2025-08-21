using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.ReviewsDTOs
{
    public class ReviewResponseDto
    {
        public string ReviewId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string? HotelId { get; set; }
        public string? PackageId { get; set; }
        public string? GuideId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string? HotelName { get; set; }
        public string? PackageName { get; set; }
        public string? GuideName { get; set; }
    }
}
