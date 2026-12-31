using CinemaTicketBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Service
{
    public interface IUserService
    {
        public void RegisterUser(RegisterUserModel user);
        public UserResponseModel? GetByEmail(string email);
        public List<UserResponseModel> GetCustomers();

    }
}
