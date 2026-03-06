using System;
using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace net.Repositories
{
    public class StatusRepository : IStatusRepository
    {
        private readonly string _connStr;

        public StatusRepository(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("Default");
        }

        string IStatusRepository.getStatus()
        {
            using (var connection = new SqlConnection(_connStr))
            {
                try
                {
                    return connection.ExecuteScalar<string>("SELECT 'running'");
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
        }
    }
}
