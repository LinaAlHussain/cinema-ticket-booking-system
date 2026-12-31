using CinemaTicketBookingSystem.Core.Common;
using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Infra.Common;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CinemaTicketBookingSystem.Infra.Repository
{
    public class HallRepository: IHallRepository
    {

        private readonly IDbContext dbContext;
        public HallRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
       public  void AddHall(Hall hall)
        {
            var p = new DynamicParameters();
            p.Add("P_NAME", hall.HallName , dbType:DbType.String, direction:ParameterDirection.Input);
            p.Add("P_ROWS", hall.RowCount, dbType: DbType.Int32, direction: ParameterDirection.Input);
            p.Add("P_COLS", hall.ColCount, dbType: DbType.Int32, direction: ParameterDirection.Input);

           

            dbContext.Connection.Execute("HALL_PKG.ADD_HALL", p, commandType: CommandType.StoredProcedure);


        }

        public void UpdateHall(int id, Hall hall)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, dbType: DbType.Decimal, direction: ParameterDirection.Input);
            p.Add("P_NAME", hall.HallName, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_ROWS", hall.RowCount, dbType: DbType.Decimal, direction: ParameterDirection.Input);
            p.Add("P_COLS", hall.ColCount, dbType: DbType.Decimal, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("HALL_PKG.UPDATE_HALL", p, commandType: CommandType.StoredProcedure);

        }

        public void DeleteHall(int id)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, dbType: DbType.Decimal, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("HALL_PKG.DELETE_HALL", p, commandType: CommandType.StoredProcedure);
        }

        public List<Hall> GetHalls()
        {
            IEnumerable<Hall> result = dbContext.Connection.Query<Hall>("HALL_PKG.GET_HALLS",commandType: CommandType.StoredProcedure );
            return result.ToList();
        }

    }
}
