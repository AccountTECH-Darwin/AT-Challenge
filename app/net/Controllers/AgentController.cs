using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using net.DTOs;
using net.Repositories;
using net.Services;

namespace net.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgentController : ControllerBase
    {
        private const string SessionCookieName = "session_id";

        private readonly IAgentRepository _agentRepo;
        private readonly ISessionRepository _sessionRepo;
        private readonly IPasswordHasher _passwordHasher;

        public AgentController(
            IAgentRepository agentRepo,
            ISessionRepository sessionRepo,
            IPasswordHasher passwordHasher)
        {
            _agentRepo      = agentRepo;
            _sessionRepo    = sessionRepo;
            _passwordHasher = passwordHasher;
        }

        private bool IsAuthenticated()
        {
            if (!Request.Cookies.TryGetValue(SessionCookieName, out var rawId) ||
                !Guid.TryParse(rawId, out var sessionId))
                return false;

            var session = _sessionRepo.GetSession(sessionId);
            return session != null && session.ExpiresAt > DateTime.UtcNow;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            if (!IsAuthenticated()) return Unauthorized();

            var agents = _agentRepo.GetAll();
            return Ok(agents.Select(a => new
            {
                id          = a.Id,
                parentId    = a.ParentId,
                firstName   = a.FirstName,
                lastName    = a.LastName,
                phoneNumber = a.PhoneNumber,
                username    = a.Username,
                status      = a.Status
            }));
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateAgentRequest request)
        {
            if (!IsAuthenticated()) return Unauthorized();

            if (string.IsNullOrWhiteSpace(request?.Username) ||
                string.IsNullOrWhiteSpace(request?.Password))
                return BadRequest(new { error = "Username and password are required." });

            if (request.Password != request.ConfirmPassword)
                return BadRequest(new { error = "Passwords do not match." });

            _agentRepo.CreateAgent(new CreateAgentDto
            {
                FirstName    = request.FirstName,
                LastName     = request.LastName,
                PhoneNumber  = request.PhoneNumber,
                Username     = request.Username,
                PasswordHash = _passwordHasher.Hash(request.Password),
                ParentId     = request.ParentId
            });

            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!IsAuthenticated()) return Unauthorized();

            var agent = _agentRepo.GetById(id);
            if (agent == null) return NotFound();

            _agentRepo.DeleteById(id, agent.ParentId);
            return Ok();
        }
    }

    public class CreateAgentRequest
    {
        public string FirstName       { get; set; }
        public string LastName        { get; set; }
        public string PhoneNumber     { get; set; }
        public string Username        { get; set; }
        public string Password        { get; set; }
        public string ConfirmPassword { get; set; }
        public int?   ParentId        { get; set; }
    }
}
