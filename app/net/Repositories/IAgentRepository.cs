using net.DTOs;
using net.Models;

namespace net.Repositories
{
    public interface IAgentRepository
    {
        Agent GetByUsername(string username);
        Agent GetById(int id);
        void UpdateStatus(int id, string status);
        bool AnyAgentExists();
        void CreateAgent(CreateAgentDto dto);
    }
}
