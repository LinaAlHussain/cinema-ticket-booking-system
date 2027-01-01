using CinemaTicketBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Core.Repository
{
    public interface IUserRepository
    {
        void RegisterUser(string fullName, string email, string passwordHash, string phone);
        User? GetByEmail(string email);
        IEnumerable<User> GetCustomers();
    }
}
