using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.ReviewsDTOs
{
    public class CreateReviewDto
    {
        [Required(ErrorMessage = "Exactly one of HotelID, PackageID, or GuideID must be provided")]
        public string? HotelId { get; set; }
        public string? PackageId { get; set; }
        public string? GuideId { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters")]
        public string Comment { get; set; } = string.Empty;
    }
}
