using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.BookingDTOs
{
    public class CreateBookingDto
    {
        [Required(ErrorMessage = "Tourist email is required")]
        [EmailAddress]
        public string TouristEmail { get; set; } = string.Empty;

        [EmailAddress]
        public string? TourGuideEmail { get; set; }

        [EmailAddress]
        public string? HotelEmail { get; set; }

        public string? RoomID { get; set; }

        public string? PackageID { get; set; }

        [Required(ErrorMessage = "Booking date is required")]
        public DateTime BookingDate { get; set; }

        [Required(ErrorMessage = "Total price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total price must be greater than 0")]
        public decimal TotalPrice { get; set; }
    }
}
