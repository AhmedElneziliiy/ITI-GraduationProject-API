using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs.PaymentDTOs;
using Models.Entities;

namespace Utility.Services.IService
{
    public interface IPaymentService
    {
        // Create a method to create a payment
        Task<PaymentResponseDto> CreatePaymentAsync(string bookingId, string userId, string paymentMethodId);

        Task<Booking> CreatePaymentTestAsync(string bookingId, double totalPrice);


    }
}
