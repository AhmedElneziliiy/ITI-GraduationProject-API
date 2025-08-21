using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Models.DTOs.RoomsDTOs
{
    public class UpdateRoomDto
    {
        [Required(ErrorMessage = "Room type is required")]
        [StringLength(50, ErrorMessage = "Room type cannot exceed 50 characters")]
        public string RoomType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price per night is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price per night must be greater than 0")]
        public decimal PricePerNight { get; set; }

        public bool IsAvailable { get; set; } = true;
        public List<IFormFile> Photos { get; set; } = new List<IFormFile>();

    }
}
