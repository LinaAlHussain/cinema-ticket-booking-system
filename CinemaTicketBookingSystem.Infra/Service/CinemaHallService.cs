using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Service
{
    public class CinemaHallService:ICinemaHallService
    {
        
            private readonly ICinemaHallRepository _hallRepository;

            public CinemaHallService(ICinemaHallRepository hallRepository)
            {
                _hallRepository = hallRepository;
            }

            public void AddHall(string name, int rows, int cols) => _hallRepository.AddHall(name, rows, cols);
            public void UpdateHall(int id, string name, int rows, int cols) => _hallRepository.UpdateHall(id, name, rows, cols);
            public void DeleteHall(int id) => _hallRepository.DeleteHall(id);
            public IEnumerable<CinemaHall> GetHalls() => _hallRepository.GetHalls();
        
    }
}
