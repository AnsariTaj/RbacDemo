using System.ComponentModel.DataAnnotations;

namespace RbacDemo.Models
{
    public class RegisterRequest
    {
        [Required]
        public string Username { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        // optional role selection on register; fallback to Viewer
        public string? Role { get; set; }
    }
}
