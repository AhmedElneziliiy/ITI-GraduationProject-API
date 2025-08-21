using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.DestinationDTOs;

namespace Models.DTOs.TourPackagesDTOs
{
    public class TourPackageResponseDto
    {
        public string PackageId { get; set; }
        public string CompanyId { get; set; }
        public string PackageName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CompanyName { get; set; }
        public List<DestinationResponseDto> Destinations { get; set; } = new List<DestinationResponseDto>();
        public List<string> PhotoUrls { get; set; } = new List<string>();
    }
}
