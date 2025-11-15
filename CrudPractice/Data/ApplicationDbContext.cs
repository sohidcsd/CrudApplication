using AspDotNetCoreCurdDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudPractice.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Student { get; set; }
    }
}
