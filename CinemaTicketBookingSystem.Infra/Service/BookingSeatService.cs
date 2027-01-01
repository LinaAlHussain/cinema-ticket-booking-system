using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Service
{
    public class BookingSeatService:IBookingSeatService
    {
        private readonly IBookingSeatRepository BookingSeatRepository;


        public BookingSeatService(IBookingSeatRepository Repository)
        {
            BookingSeatRepository= Repository;
        }
    }
}
