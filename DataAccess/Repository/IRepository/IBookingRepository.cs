using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.Entities;

namespace DataAccess.Repository.IRepository
{
    public interface IBookingRepository
    {
        Task<decimal> GetTotalPricesAsync();
        Task<Booking> AddAsync(Booking booking);
        Task<Booking> GetByIdAsync(string bookingId);
        Task<IEnumerable<Booking>> GetByTouristAsync(string userId);
        Task<IEnumerable<Booking>> GetByProviderAsync(string providerId, string providerType);
        Task<IEnumerable<Booking>> GetByStatusAsync(string status);
        Task UpdateAsync(Booking booking);
        Task DeleteAsync(string bookingId);
    }
}
