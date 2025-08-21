using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Models.DTOs.TourPackagesDTOs
{
    public class CreateTourPackageDto
    {
        public string PackageName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<string> DestinationIds { get; set; } = new List<string>();
        public List<IFormFile> Photos { get; set; } = new List<IFormFile>();
    }
}
