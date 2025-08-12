using Microsoft.AspNetCore.Mvc;
using RbacDemo.Models;
using RbacDemo.Services;

namespace RbacDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly IJwtService _jwt;

        public AuthController(IAuthService auth, IJwtService jwt)
        {
            _auth = auth;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            try
            {
                var role = string.IsNullOrWhiteSpace(req.Role) ? Models.Role.Viewer : req.Role;
                var user = await _auth.RegisterAsync(req.Username, req.Password, role);
                return CreatedAtAction(nameof(Register), new { id = user.Id }, new { user.Id, user.Username, user.Role });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _auth.ValidateCredentialsAsync(req.Username, req.Password);
            if (user == null) return Unauthorized(new { error = "Invalid username or password." });

            var token = _jwt.GenerateToken(user);
            return Ok(new { token, user = new { user.Id, user.Username, user.Role } });
        }
    }
}
