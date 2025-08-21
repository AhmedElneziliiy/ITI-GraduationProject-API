using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Models.DTOs.PaymentDTOs;
using Models.Entities;
using Stripe;
using Utility.Services.IService;

namespace Utility.Services
{
    public class PaymentService: IPaymentService
    {
        private readonly EgyptTripDbContext _context;
        private readonly IConfiguration _configuration;
        public PaymentService(EgyptTripDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        public async Task<Booking> CreatePaymentTestAsync(string bookingId, double totalPrice)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.BookingID == bookingId);
            StripeConfiguration.ApiKey = _configuration["StripeSetting:SecretKey"];
            
            PaymentIntentService paymentIntentService = new PaymentIntentService();

            PaymentIntent _intent;
            
            if (string.IsNullOrEmpty(booking.PaymentIntentId))
            {
                var option = new PaymentIntentCreateOptions
                {
                    Amount = (long)(totalPrice * 100), // Convert to cents
                    Currency = "USD", 
                    PaymentMethodTypes = new List<string> { "card" },
                };
            
                _intent = await paymentIntentService.CreateAsync(option);
                booking.PaymentIntentId = _intent.Id;

                booking.ClientSecret = _intent.ClientSecret;
            }
            else
            {
                var option= new PaymentIntentUpdateOptions
                {
                    Amount = (long)(totalPrice * 100), // Convert to cents
                };
                
                await paymentIntentService.UpdateAsync(booking.PaymentIntentId, option);
            }

            booking.Status = "Confirmed"; // Assuming the status is set to Pending initially
            await _context.SaveChangesAsync();
            //to fill response
            return booking;
        }



        public async Task<PaymentResponseDto> CreatePaymentAsync(string bookingId, string userId, string paymentMethodId)
        {
            try
            {
                var booking = await _context.Bookings
                    .FirstOrDefaultAsync(b => b.BookingID == bookingId);
                if (booking == null)
                    return new PaymentResponseDto { Errors = new List<string> { "Booking not found" } };

                if (booking.UserID != userId)
                    return new PaymentResponseDto { Errors = new List<string> { "User not authorized for this booking" } };

                if (booking.TotalPrice <= 0)
                    return new PaymentResponseDto { Errors = new List<string> { "Invalid booking amount" } };

                var options = new PaymentIntentCreateOptions
                {
                    Amount = (long)(booking.TotalPrice * 100), // Convert to cents
                    Currency = "usd", // Fixed to USD
                    PaymentMethodTypes = new List<string> { "card" },
                    Description = $"Payment for Booking ID: {bookingId}",
                    Metadata = new Dictionary<string, string>
                    {
                        { "BookingID", bookingId },
                        { "UserID", userId }
                    }
                };

                if (!string.IsNullOrEmpty(paymentMethodId))
                {
                    options.PaymentMethod = paymentMethodId;
                    options.Confirm = true; // Attempt to confirm immediately
                }

                var service = new PaymentIntentService();
                var paymentIntent = await service.CreateAsync(options);

                // Update booking status if payment is confirmed
                if (paymentIntent.Status == "succeeded")
                {
                    booking.Status = "Paid";
                    await _context.SaveChangesAsync();
                }

                return new PaymentResponseDto
                {
                    ClientSecret = paymentIntent.ClientSecret,
                    PaymentIntentId = paymentIntent.Id,
                    Status = paymentIntent.Status,
                    Errors = null
                };
            }
            catch (StripeException ex)
            {
                return new PaymentResponseDto
                {
                    Errors = new List<string> { $"Payment error: {ex.StripeError.Message}" }
                };
            }
        }
    }
}
