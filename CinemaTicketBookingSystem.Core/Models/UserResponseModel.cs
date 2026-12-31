using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Models
{
    public  class UserResponseModel
    {
        public decimal UserId { get; set; }
        public string Fullname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
