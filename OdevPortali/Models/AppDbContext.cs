using Microsoft.EntityFrameworkCore;

namespace OdevPortali.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<HomeworkAssignment> HomeworkAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(e =>
            {
                e.Property(u => u.UserName).HasMaxLength(50);
                e.Property(u => u.Email).HasMaxLength(100);
                e.Property(u => u.Role).HasMaxLength(20);
                e.HasIndex(u => u.UserName).IsUnique();
                e.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Course>(e =>
            {
                e.Property(c => c.Name).HasMaxLength(150);
                e.Property(c => c.Code).HasMaxLength(20);
                e.HasIndex(c => c.Code).IsUnique();
                e.HasOne(c => c.Teacher)
                    .WithMany()
                    .HasForeignKey(c => c.TeacherId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Homework>(e =>
            {
                e.Property(h => h.Title).HasMaxLength(200);
                e.HasOne(h => h.Course)
                    .WithMany(c => c.Homeworks)
                    .HasForeignKey(h => h.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HomeworkAssignment>(e =>
            {
                e.HasOne(a => a.Homework)
                    .WithMany(h => h.Assignments)
                    .HasForeignKey(a => a.HomeworkId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(a => a.Student)
                    .WithMany()
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Aynı ödev aynı öğrenciye iki kez atanamaz
                e.HasIndex(a => new { a.HomeworkId, a.StudentId }).IsUnique();
            });
        }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
