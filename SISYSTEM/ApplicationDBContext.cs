using Microsoft.EntityFrameworkCore;
using SISYSTEM.Models;

namespace SISYSTEM
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<Course>()
                .HasOne(c => c.Department).WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Instructor>()
                .HasOne(i => i.Department).WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartmentId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Enrollment>()
                .HasOne(e => e.Subject).WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);


            builder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);
                entity.HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict); 
            });


            builder.Entity<Instructor>(entity =>
            {
                entity.HasKey(i => i.InstructorId);
                entity.HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict); 
            });


            builder.Entity<Subject>(entity =>
            {
                entity.HasKey(s => s.SubjectId);
                entity.HasOne(s => s.Instructor)
                .WithMany(i => i.Subjects)
                .HasForeignKey(s => s.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);
                entity.HasOne(s => s.Course)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Restrict); 
            });


            builder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);
                entity.Property(e => e.Grade).HasColumnType("decimal(5, 2)");

                entity.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade); 

                entity.HasOne(e => e.Subject)
                .WithMany(sub => sub.Enrollments)
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.Restrict); 
            });
        }
    }
}
