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
    public class UserRepository: IUserRepository
    {
        private readonly IDbContext _dbContext;


        public UserRepository(IDbContext connection)
        {
            _dbContext = connection;
        }




        public void RegisterUser(string fullName, string email, string passwordHash, string phone)
        {
            var parameters = new DynamicParameters();
            parameters.Add("P_NAME", fullName, DbType.String, ParameterDirection.Input);
            parameters.Add("P_EMAIL", email, DbType.String, ParameterDirection.Input);
            parameters.Add("P_HASH", passwordHash, DbType.String, ParameterDirection.Input);
            parameters.Add("P_PHONE", phone, DbType.String, ParameterDirection.Input);

            _dbContext.Connection.Execute(
                "USER_PKG.REGISTER_USER",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public User? GetByEmail(string email)
        {
            var parameters = new DynamicParameters();
            parameters.Add("P_EMAIL", email, DbType.String, ParameterDirection.Input);

            return _dbContext.Connection.QueryFirstOrDefault<User>(
                "USER_PKG.GET_BY_EMAIL",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<User> GetCustomers()
        {
            return _dbContext.Connection.Query<User>(
                "USER_PKG.GET_CUSTOMERS",
                commandType: CommandType.StoredProcedure);
        }


    }
}
