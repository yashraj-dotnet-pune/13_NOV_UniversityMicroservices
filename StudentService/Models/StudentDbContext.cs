using Microsoft.EntityFrameworkCore;

namespace StudentService.Models
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options) { }
        public DbSet<Enrollment> Enrollments { get; set; }
    }
}
