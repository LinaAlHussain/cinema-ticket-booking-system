using CinemaTicketBookingSystem.Core.Common;
using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Repository
{
    public class CinemaHallRepository : ICinemaHallRepository
    {
        private readonly IDbContext _dbContext;

        public CinemaHallRepository(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddHall(string name, int rows, int cols)
        {
            var p = new DynamicParameters();
            p.Add("P_NAME", name, DbType.String, ParameterDirection.Input);
            p.Add("P_ROWS", rows, DbType.Int32, ParameterDirection.Input);
            p.Add("P_COLS", cols, DbType.Int32, ParameterDirection.Input);

            _dbContext.Connection.Execute("HALL_PKG.ADD_HALL", p, commandType: CommandType.StoredProcedure);
        }

        public void UpdateHall(int id, string name, int rows, int cols)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, DbType.Int32, ParameterDirection.Input);
            p.Add("P_NAME", name, DbType.String, ParameterDirection.Input);
            p.Add("P_ROWS", rows, DbType.Int32, ParameterDirection.Input);
            p.Add("P_COLS", cols, DbType.Int32, ParameterDirection.Input);

            _dbContext.Connection.Execute("HALL_PKG.UPDATE_HALL", p, commandType: CommandType.StoredProcedure);
        }

        public void DeleteHall(int id)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, DbType.Int32, ParameterDirection.Input);

            _dbContext.Connection.Execute("HALL_PKG.DELETE_HALL", p, commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<CinemaHall> GetHalls()
        {
            return _dbContext.Connection.Query<CinemaHall>("HALL_PKG.GET_HALLS", commandType: CommandType.StoredProcedure);
        }
    }
}
