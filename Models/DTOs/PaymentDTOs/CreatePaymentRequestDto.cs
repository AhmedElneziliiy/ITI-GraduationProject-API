using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.PaymentDTOs
{
    public class CreatePaymentRequestDto
    {
        public string BookingId { get; set; }
        public double TotalPrice { get; set; }
    }
}
