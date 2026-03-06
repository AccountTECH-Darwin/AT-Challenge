using System.Collections.Generic;
using net.DTOs;
using net.Models;

namespace net.Repositories
{
    public interface IAgentRepository
    {
        Agent GetByUsername(string username);
        Agent GetById(int id);
        IEnumerable<Agent> GetAll();
        void UpdateStatus(int id, string status);
        bool AnyAgentExists();
        void CreateAgent(CreateAgentDto dto);
        void DeleteById(int id, int? newParentId);
    }
}
