using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Models
{
    public class LoginModel
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
