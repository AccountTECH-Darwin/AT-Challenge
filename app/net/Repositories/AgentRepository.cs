using System.Collections.Generic;
using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using net.DTOs;
using net.Models;

namespace net.Repositories
{
    public class AgentRepository : IAgentRepository
    {
        private readonly string _connStr;

        public AgentRepository(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("Default");
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connStr);

        public Agent GetByUsername(string username)
        {
            using (var conn = CreateConnection())
            {
                return conn.QuerySingleOrDefault<Agent>(
                    "SELECT Id, FirstName, LastName, PhoneNumber, Username, PasswordHash, Status, CreatedAt FROM Agents WHERE Username = @Username",
                    new { Username = username });
            }
        }

        public Agent GetById(int id)
        {
            using (var conn = CreateConnection())
            {
                return conn.QuerySingleOrDefault<Agent>(
                    "SELECT Id, FirstName, LastName, PhoneNumber, Username, PasswordHash, Status, CreatedAt FROM Agents WHERE Id = @Id",
                    new { Id = id });
            }
        }

        public void UpdateStatus(int id, string status)
        {
            using (var conn = CreateConnection())
            {
                conn.Execute(
                    "UPDATE Agents SET Status = @Status WHERE Id = @Id",
                    new { Status = status, Id = id });
            }
        }

        public bool AnyAgentExists()
        {
            using (var conn = CreateConnection())
            {
                return conn.ExecuteScalar<int>("SELECT COUNT(1) FROM Agents") > 0;
            }
        }

        public IEnumerable<Agent> GetAll()
        {
            using (var conn = CreateConnection())
            {
                return conn.Query<Agent>(
                    "SELECT Id, ParentId, FirstName, LastName, PhoneNumber, Username, Status, CreatedAt FROM Agents ORDER BY Id");
            }
        }

        public void CreateAgent(CreateAgentDto dto)
        {
            using (var conn = CreateConnection())
            {
                conn.Execute(
                    @"INSERT INTO Agents (ParentId, FirstName, LastName, PhoneNumber, Username, PasswordHash)
                      VALUES (@ParentId, @FirstName, @LastName, @PhoneNumber, @Username, @PasswordHash)",
                    new
                    {
                        dto.ParentId,
                        dto.FirstName,
                        dto.LastName,
                        dto.PhoneNumber,
                        dto.Username,
                        dto.PasswordHash
                    });
            }
        }

        public void DeleteById(int id, int? newParentId)
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    // Reparent the deleted agent's children to preserve the lineage
                    conn.Execute(
                        "UPDATE Agents SET ParentId = @NewParentId WHERE ParentId = @Id",
                        new { NewParentId = newParentId, Id = id }, tx);

                    conn.Execute("DELETE FROM Agents WHERE Id = @Id", new { Id = id }, tx);
                    tx.Commit();
                }
            }
        }
    }
}
