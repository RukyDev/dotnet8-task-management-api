using Microsoft.EntityFrameworkCore;
using SeamLessTodoAPI.Model;

namespace SeamLessTodoAPI.Migrations
{
    public class AppDbContext : DbContext
    {
        public DbSet<ToDo> ToDos { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<ExternalTodo> externalTodos { get; set; }
        public DbSet<Weather> weathers { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ToDo>()
                .Property(t => t.Priority)
                .HasConversion<string>(); // Enum to string conversion

            base.OnModelCreating(modelBuilder);
        }
    }
}
