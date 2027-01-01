using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Service
{
    public class ShowTimeService:IShowTimeService
    {
        private readonly IShowTimeRepository _repo;
        public ShowTimeService(IShowTimeRepository repo) => _repo = repo;

        public void AddShowtime(int movieId, int hallId, decimal ticketPrice, DateTime startDateTime)
            => _repo.AddShowtime(movieId, hallId, ticketPrice, startDateTime);

        public void UpdateShowtime(int id, int movieId, int hallId, decimal ticketPrice, DateTime startDateTime)
            => _repo.UpdateShowtime(id, movieId, hallId, ticketPrice, startDateTime);

        public void CancelShowtime(int id) => _repo.CancelShowtime(id);
        public IEnumerable<dynamic> GetByMovie(int movieId) => _repo.GetByMovie(movieId);
        public dynamic? GetById(int id) => _repo.GetById(id);
        public IEnumerable<dynamic> GetAll() => _repo.GetAll();

    }
}
