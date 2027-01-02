using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Infra.Service
{
    public class HallService: IHallService
    {
        private readonly IHallRepository _hallRepository;
        public HallService(IHallRepository hallRepository)
        {
            _hallRepository = hallRepository;
        }

        public void AddHall(Hall hall)
        {
            _hallRepository.AddHall(hall);
        }
        public void UpdateHall(int id, Hall hall)
        {
            _hallRepository.UpdateHall(id, hall);

        }
        public void DeleteHall(int id)
        {
            _hallRepository.DeleteHall(id);
        }
        public List<Hall> GetHalls()
        {
            return _hallRepository.GetHalls();
        }

    }
}
