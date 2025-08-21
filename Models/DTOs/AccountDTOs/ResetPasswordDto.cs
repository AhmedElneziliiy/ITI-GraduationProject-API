using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.AccountDTOs
{
    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "Email is required.")]
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }

        public string? Token { get; set; }
        public string? Email { get; set; }

    }
}
