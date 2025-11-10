using Microsoft.EntityFrameworkCore;
using StudentManagementApp.Models;

namespace StudentManagementApp.Data
{
    public class SchoolContext : DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) 
            : base(options)
        {
        }

        // DbSet properties - these become tables in the database
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        // Configure the model (optional but recommended)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Student entity
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            });

            // Configure Course entity
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(500);
                
                // Configure relationship: One Student has Many Courses
                entity.HasOne(c => c.Student)
                      .WithMany(s => s.Courses)
                      .HasForeignKey(c => c.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed some initial data (optional)
            modelBuilder.Entity<Student>().HasData(
                new Student 
                { 
                    Id = 1, 
                    FirstName = "John", 
                    LastName = "Doe", 
                    Email = "john.doe@example.com",
                    EnrollmentDate = new DateTime(2024, 1, 15)
                },
                new Student 
                { 
                    Id = 2, 
                    FirstName = "Jane", 
                    LastName = "Smith", 
                    Email = "jane.smith@example.com",
                    EnrollmentDate = new DateTime(2024, 1, 20)
                }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course 
                { 
                    Id = 1, 
                    Title = "Mathematics 101", 
                    Description = "Introduction to Calculus",
                    Credits = 3,
                    StudentId = 1
                },
                new Course 
                { 
                    Id = 2, 
                    Title = "Physics 101", 
                    Description = "Classical Mechanics",
                    Credits = 4,
                    StudentId = 1
                },
                new Course 
                { 
                    Id = 3, 
                    Title = "Computer Science 101", 
                    Description = "Programming Fundamentals",
                    Credits = 3,
                    StudentId = 2
                }
            );
        }
    }
}
