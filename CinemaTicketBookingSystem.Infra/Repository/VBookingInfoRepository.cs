using CinemaTicketBookingSystem.Core.Common;
using CinemaTicketBookingSystem.Core.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Repository
{
    public class VBookingInfoRepository:IVBookingInfoRepository
    {
        private readonly IDbContext Connection;


        public VBookingInfoRepository(IDbContext connection)
        {
            Connection = connection;
        }
    }
}
