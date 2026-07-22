using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Core.Entities;

namespace StudentManagementSystem.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Email).IsRequired().HasMaxLength(150);
                entity.Property(s => s.Course).IsRequired().HasMaxLength(100);
                entity.HasIndex(s => s.Email).IsUnique();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
