using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Service
{
    public interface ILoginService
    {
        string? Login(string email, string password);
    }
}
