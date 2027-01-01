using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Service
{
    public class VBookingInfoService:IVBookingInfoService
    {
        private readonly IVBookingInfoRepository VBookingInfoRepository;


        public VBookingInfoService(IVBookingInfoRepository Repository)
        {
            VBookingInfoRepository = Repository;
        }


    }
}
