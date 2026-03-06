using System;
using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using net.Models;

namespace net.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly string _connStr;

        public SessionRepository(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("Default");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connStr);

        public Guid CreateSession(int agentId, DateTime expiresAt)
        {
            using (var conn = CreateConnection())
            {
                return conn.ExecuteScalar<Guid>(
                    "INSERT INTO Sessions (AgentId, ExpiresAt) OUTPUT INSERTED.Id VALUES (@AgentId, @ExpiresAt)",
                    new { AgentId = agentId, ExpiresAt = expiresAt });
            }
        }

        public Session GetSession(Guid id)
        {
            using (var conn = CreateConnection())
            {
                return conn.QuerySingleOrDefault<Session>(
                    "SELECT Id, AgentId, CreatedAt, ExpiresAt FROM Sessions WHERE Id = @Id",
                    new { Id = id });
            }
        }

        public void DeleteSession(Guid id)
        {
            using (var conn = CreateConnection())
            {
                conn.Execute("DELETE FROM Sessions WHERE Id = @Id", new { Id = id });
            }
        }
    }
}
