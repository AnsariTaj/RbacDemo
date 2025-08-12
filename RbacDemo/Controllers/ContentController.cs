using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RbacDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContentController : ControllerBase
    {
        // Public/read route - accessible by Viewer,Editor,Admin
        [HttpGet]
        [Authorize(Roles = "Admin,Editor,Viewer")]
        public IActionResult GetContent()
        {
            var data = new
            {
                Title = "Public content",
                Body = "This is content visible to Viewer/Editor/Admin roles.",
                Timestamp = DateTime.UtcNow
            };
            return Ok(data);
        }

        // Create/edit route - Editor & Admin
        [HttpPost]
        [Authorize(Roles = "Admin,Editor")]
        public IActionResult CreateContent([FromBody] object payload)
        {
            // pretend we saved the content
            return Created("", new { message = "Content created/edited", payload });
        }

        // Admin-only special action
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteContent(int id)
        {
            // pretend delete
            return Ok(new { message = $"Content {id} deleted (mock)" });
        }
    }
}
