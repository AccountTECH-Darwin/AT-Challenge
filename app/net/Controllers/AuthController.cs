using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using net.Repositories;
using net.Services;

namespace net.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private const string SessionCookieName = "session_id";
        private static readonly TimeSpan SessionDuration = TimeSpan.FromHours(8);

        private readonly IAgentRepository _agentRepo;
        private readonly ISessionRepository _sessionRepo;
        private readonly IPasswordHasher _passwordHasher;

        public AuthController(
            IAgentRepository agentRepo,
            ISessionRepository sessionRepo,
            IPasswordHasher passwordHasher)
        {
            _agentRepo      = agentRepo;
            _sessionRepo    = sessionRepo;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Username) ||
                string.IsNullOrWhiteSpace(request?.Password))
            {
                return BadRequest(new { error = "Username and password are required." });
            }

            var agent = _agentRepo.GetByUsername(request.Username);
            if (agent == null || !_passwordHasher.Verify(request.Password, agent.PasswordHash))
                return StatusCode(401, new { error = "Invalid username or password." });

            _agentRepo.UpdateStatus(agent.Id, "active");

            var expiresAt = DateTime.UtcNow.Add(SessionDuration);
            var sessionId = _sessionRepo.CreateSession(agent.Id, expiresAt);

            Response.Cookies.Append(SessionCookieName, sessionId.ToString(), new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Path     = "/",
                Expires  = expiresAt
            });

            return Ok(new { id = agent.Id, username = agent.Username, status = "active" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            if (Request.Cookies.TryGetValue(SessionCookieName, out var rawId) &&
                Guid.TryParse(rawId, out var sessionId))
            {
                _sessionRepo.DeleteSession(sessionId);
            }

            Response.Cookies.Delete(SessionCookieName, new CookieOptions { Path = "/" });
            return Ok();
        }

        [HttpGet("me")]
        public IActionResult Me()
        {
            if (!Request.Cookies.TryGetValue(SessionCookieName, out var rawId) ||
                !Guid.TryParse(rawId, out var sessionId))
            {
                return Unauthorized();
            }

            var session = _sessionRepo.GetSession(sessionId);
            if (session == null || session.ExpiresAt <= DateTime.UtcNow)
                return Unauthorized();

            var agent = _agentRepo.GetById(session.AgentId);
            if (agent == null) return Unauthorized();

            return Ok(new { id = agent.Id, username = agent.Username, status = agent.Status });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
