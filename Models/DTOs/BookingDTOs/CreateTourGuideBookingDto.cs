using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.BookingDTOs
{
    public class CreateTourGuideBookingDto
    {
        [Required(ErrorMessage = "Tourist email is required")]
        [EmailAddress]
        public string TouristEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tour Guide ID is required")]
        public string TourGuideID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Booking date is required")]
        public DateTime BookingDate { get; set; }

        [Required(ErrorMessage = "Total price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total price must be greater than 0")]
        public decimal TotalPrice { get; set; }
    }
}
