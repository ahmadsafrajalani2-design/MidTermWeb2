using Microsoft.EntityFrameworkCore;
using MidTermWeb2.DAL.Entities;
using System.Reflection.Emit;

namespace MidTermWeb2.DAL.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Semester> Semesters { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // A student can't register for the same course twice in the same semester
        modelBuilder.Entity<Registration>()
            .HasIndex(r => new { r.StudentId, r.CourseId, r.SemesterId })
            .IsUnique();
    }
}