using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RbacDemo.Models;
using RbacDemo.Services;

namespace RbacDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // all endpoints require Admin
    public class UserManagementController : ControllerBase
    {
        private readonly IAuthService _auth;

        public UserManagementController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _auth.GetAllUsersAsync();
            var dto = users.Select(u => new { u.Id, u.Username, u.Role }).ToList();
            return Ok(dto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var user = await _auth.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(new { user.Id, user.Username, user.Role });
        }

        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] string newRole)
        {
            if (!Role.All.Contains(newRole)) return BadRequest(new { error = "Invalid role" });
            var ok = await _auth.UpdateUserRoleAsync(id, newRole);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _auth.DeleteUserAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
