using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Models;
using System.Reflection.Emit;

namespace P01_StudentSystem.Data
{
    public class StudentSystemContext : DbContext
    {
        public StudentSystemContext()
        {
        }

        public StudentSystemContext(DbContextOptions<StudentSystemContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<HomeworkSubmission> HomeworkSubmissions { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=StudentSystemDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.Property(s => s.Name)
                      .HasMaxLength(100)
                      .IsUnicode(true);

                entity.Property(s => s.PhoneNumber)
                      .HasMaxLength(10)
                      .IsUnicode(false);
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.Property(c => c.Name)
                      .HasMaxLength(80)
                      .IsUnicode(true);

                entity.Property(c => c.Description)
                      .IsUnicode(true);

                entity.Property(c => c.Price)
                      .HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Resource>(entity =>
            {
                entity.Property(r => r.Name)
                      .HasMaxLength(50)
                      .IsUnicode(true);

                entity.Property(r => r.Url)
                      .IsUnicode(false);
            });

            modelBuilder.Entity<HomeworkSubmission>(entity =>
            {
                entity.Property(h => h.Content)
                      .IsUnicode(false);
            });

            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    StudentId = 1,
                    Name = "Ahmed",
                    PhoneNumber = "0101234567",
                    RegisteredOn = new DateTime(2026, 1, 10),
                    Birthday = new DateTime(2003, 5, 15)
                },
                new Student
                {
                    StudentId = 2,
                    Name = "Sara",
                    PhoneNumber = "0119876543",
                    RegisteredOn = new DateTime(2026, 2, 1),
                    Birthday = new DateTime(2004, 8, 22)
                }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    CourseId = 1,
                    Name = "EF Core Fundamentals",
                    Description = " Entity Framework Core",
                    StartDate = new DateTime(2026, 3, 1),
                    EndDate = new DateTime(2026, 4, 15),
                    Price = 2500m
                },
                new Course
                {
                    CourseId = 2,
                    Name = "ASP.NET Core API",
                    Description = "Bulding",
                    StartDate = new DateTime(2026, 5, 1),
                    EndDate = new DateTime(2026, 6, 30),
                    Price = 4000m
                }
            );

            modelBuilder.Entity<StudentCourse>().HasData(
                new StudentCourse { StudentId = 1, CourseId = 1 },
                new StudentCourse { StudentId = 1, CourseId = 2 },
                new StudentCourse { StudentId = 2, CourseId = 1 }
            );

            modelBuilder.Entity<Resource>().HasData(
                new Resource
                {
                    ResourceId = 1,
                    Name = "Intro Slides",
                    Url = "https://example.com/slides.pdf",
                    ResourceType = ResourceType.Presentation,
                    CourseId = 1
                },
                new Resource
                {
                    ResourceId = 2,
                    Name = "Session 01 Video",
                    Url = "https://example.com/video1.mp4",
                    ResourceType = ResourceType.Video,
                    CourseId = 1
                }
            );

            modelBuilder.Entity<HomeworkSubmission>().HasData(
                new HomeworkSubmission
                {
                    HomeworkId = 1,
                    Content = "https://Task.com/submsions/hw1.pdf",
                    ContentType = ContentType.Zip,
                    SubmissionTime = new DateTime(2026, 3, 10),
                    StudentId = 1,
                    CourseId = 1
                },
                new HomeworkSubmission
                {
                    HomeworkId = 2,
                    Content = "https://Task.com/submsions/hw2.pdf",
                    ContentType = ContentType.Pdf,
                    SubmissionTime = new DateTime(2026, 3, 12),
                    StudentId = 2,
                    CourseId = 1
                }
            );
        }
    }
}