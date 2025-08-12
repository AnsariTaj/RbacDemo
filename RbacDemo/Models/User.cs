using System.ComponentModel.DataAnnotations;

namespace RbacDemo.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = null!;

        // store hashed password
        [Required]
        public string PasswordHash { get; set; } = null!;

        // single role for simplicity; you can change to ICollection<string> for multiple roles
        [Required]
        public string Role { get; set; } //= Role.Viewer;
    }
}
