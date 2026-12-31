using CinemaTicketBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Repository
{
    public interface IHallRepository
    {
        void AddHall(Hall hall);

        void UpdateHall(int id, Hall hall);

        void DeleteHall(int id);

        public List<Hall> GetHalls();
    }
}
