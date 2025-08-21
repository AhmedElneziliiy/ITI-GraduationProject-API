using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.PaymentDTOs;
using Utility.Services.IService;
using Models.Entities;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class PaymentController: ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("CreatePayment")]
        public async Task<ActionResult<Booking>> CreatePaymentAsync([FromBody] CreatePaymentRequestDto paymentRequest)
        {
            return await _paymentService.CreatePaymentTestAsync(paymentRequest.BookingId, paymentRequest.TotalPrice);
                
        }
    }
}
