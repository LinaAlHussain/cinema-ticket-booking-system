using CinemaTicketBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Repository
{
    public interface IUserRepository
    {
        public void RegisterUser(User user);
        public User? GetByEmail(string email);
        public List<User> GetCustomers();
    }
}
