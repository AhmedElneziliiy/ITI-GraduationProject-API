using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.TourGuideDTOs
{
    public class TourGuideResponseDto
    {
        public string GuideID { get; set; } = string.Empty;
        public string GuideName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Languages { get; set; } = string.Empty;
        public string AreasCovered { get; set; } = string.Empty;
        public decimal PricePerHour { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public decimal AverageRating { get; set; }
        public int TotalBookings { get; set; }
        public bool IsAvailable { get; set; } = true;
        public List<string> PhotoUrls { get; set; } = new List<string>();
    }
}
