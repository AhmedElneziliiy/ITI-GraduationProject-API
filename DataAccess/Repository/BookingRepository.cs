using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccess.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly EgyptTripDbContext _context;

        public BookingRepository(EgyptTripDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetTotalPricesAsync()
        {
            return await _context.Bookings
             .Where(b => b.Status == "Confirmed")
             .SumAsync(b => b.TotalPrice);
        }
        public async Task<Booking> AddAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking> GetByIdAsync(string bookingId)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.TourPackage)
                .Include(b => b.Hotel)
                .Include(b => b.Room)
                .Include(b => b.TourGuide)
                .FirstOrDefaultAsync(b => b.BookingID == bookingId);
        }

        public async Task<IEnumerable<Booking>> GetByTouristAsync(string userId)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.TourPackage)
                .Include(b => b.Hotel)
                .Include(b => b.Room)
                .Include(b => b.TourGuide)
                .Where(b => b.UserID == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByProviderAsync(string providerId, string providerType)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.TourPackage)
                .Include(b => b.Hotel)
                .Include(b => b.Room)
                .Include(b => b.TourGuide)
                .Where(b => (providerType == "TourGuide" && b.GuideID == providerId) ||
                            (providerType == "Hotel" && b.HotelID == providerId) ||
                            (providerType == "TourismCompany" && b.PackageID != null && b.TourPackage.CompanyID == providerId))
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByStatusAsync(string status)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.TourPackage)
                .Include(b => b.Hotel)
                .Include(b => b.Room)
                .Include(b => b.TourGuide)
                .Where(b => b.Status == status)
                .ToListAsync();
        }

        public async Task UpdateAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
        }

        
    }
}
