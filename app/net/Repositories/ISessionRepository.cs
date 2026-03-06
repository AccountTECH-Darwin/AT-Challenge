using System;
using net.Models;

namespace net.Repositories
{
    public interface ISessionRepository
    {
        Guid CreateSession(int agentId, DateTime expiresAt);
        Session GetSession(Guid id);
        void DeleteSession(Guid id);
    }
}
