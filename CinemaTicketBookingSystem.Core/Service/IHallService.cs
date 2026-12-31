using CinemaTicketBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Service
{
    public  interface IHallService
    {
        public void AddHall(Hall hall);
        public void UpdateHall(int id, Hall hall);
        public void DeleteHall(int id);
        public List<Hall> GetHalls();
    }
}
