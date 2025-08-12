using Microsoft.EntityFrameworkCore;
using RbacDemo.Models;

namespace RbacDemo.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) 
        {
                
        }

        public DbSet<User> Users { get; set; } = null!;
    }
}
