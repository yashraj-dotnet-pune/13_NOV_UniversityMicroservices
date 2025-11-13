using Microsoft.EntityFrameworkCore;

namespace CourseService.Models
{
    public class CourseDbContext : DbContext
    {
        public CourseDbContext(DbContextOptions<CourseDbContext> options) : base(options) { }
        public DbSet<Course> Courses { get; set; }
    }
}
