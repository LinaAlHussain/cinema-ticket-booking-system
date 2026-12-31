using CinemaTicketBookingSystem.Core.Common;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace CinemaTicketBookingSystem.Infra.Common
{
    public class DbContext: IDbContext
    {
        private DbConnection connection;
        private readonly IConfiguration configuration;
        public DbContext(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public DbConnection Connection
        {
            get
            {
                if (connection == null)
                {
                    connection = new OracleConnection(configuration["ConnectionStrings:DBConnectionString"]);
                    connection.Open();
                }
                else if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                return connection;
            }

        }


    }
}
