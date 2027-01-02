using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Models
{
    public class RegisterUserModel
    {
        public string Fullname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
