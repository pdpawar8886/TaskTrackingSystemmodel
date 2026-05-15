using Microsoft.EntityFrameworkCore;
using TaskTrackingSystem;
using TaskTrackingSystemmodel.model;

namespace TaskTrackingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> TasksDB { get; set; }
    }
}