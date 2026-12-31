using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using System.Linq;
namespace CinemaTicketBookingSystem.Infra.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;

        }
        public void RegisterUser(RegisterUserModel user)
        {


            User newUser = new User
            {
                Fullname = user.Fullname,
                Email = user.Email,
                Phone = user.Phone
            };
            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, user.Password);
            _userRepository.RegisterUser(newUser);


        }
        public UserResponseModel? GetByEmail(string email)
        {
            User? user = _userRepository.GetByEmail(email);

            if (user == null)
                return null;

            return new UserResponseModel
            {
                UserId = user.UserId,
                Fullname = user.Fullname,
                Email = user.Email,
                Role = user.Role,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt
            };
        }
        public List<UserResponseModel> GetCustomers()
        {
            List<User> users = _userRepository.GetCustomers();

            return users.Select(user => new UserResponseModel
            {
                UserId = user.UserId,
                Fullname = user.Fullname,
                Email = user.Email,
                Role = user.Role,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt
            }).ToList();
        } 
    }
}
