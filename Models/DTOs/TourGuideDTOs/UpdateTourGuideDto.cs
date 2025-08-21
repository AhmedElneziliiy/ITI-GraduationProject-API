using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Models.DTOs.TourGuideDTOs
{
    public class UpdateTourGuideDto
    {
        public string GuideName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Languages { get; set; } = string.Empty;
        public string AreasCovered { get; set; } = string.Empty;
        public decimal PricePerHour { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public List<IFormFile> Photos { get; set; } = new List<IFormFile>();
    }
}
