using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.BookingDTOs;

namespace Utility.Services.IService
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto);
        Task<BookingResponseDto> GetBookingByIdAsync(string bookingId);
        Task<IEnumerable<BookingResponseDto>> GetBookingsByTouristAsync(string touristEmail);
        Task<IEnumerable<BookingResponseDto>> GetBookingsByProviderAsync(string providerEmail);
        Task<IEnumerable<BookingResponseDto>> GetBookingsByStatusAsync(string status);
        Task<BookingResponseDto> UpdateBookingAsync(string bookingId, UpdateBookingDto dto);
        Task DeleteBookingAsync(string bookingId);
        Task<BookingResponseDto> CreateHotelBookingAsync(CreateHotelBookingDto dto);
        Task<BookingResponseDto> CreateTourGuideBookingAsync(CreateTourGuideBookingDto dto);
        Task<BookingResponseDto> CreatePackageBookingAsync(CreatePackageBookingDto dto);
    }
}
