using Microsoft.EntityFrameworkCore;
using MidTermWeb2.DAL.Data;
using MidTermWeb2.DAL.Entities;

namespace MidTermWeb2.DAL.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly AppDbContext _context;

    public RegistrationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Student?> GetStudentByIdAsync(int studentId) =>
        await _context.Students.FirstOrDefaultAsync(s => s.Id == studentId);

    public async Task<Course?> GetCourseByIdAsync(int courseId) =>
        await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId);

    public async Task<Semester?> GetSemesterByDateAsync(DateTime date) =>
        await _context.Semesters.FirstOrDefaultAsync(s => s.StartDate <= date && s.EndDate >= date);

    public async Task<bool> RegistrationExistsAsync(int studentId, int courseId, int semesterId) =>
        await _context.Registrations.AnyAsync(r =>
            r.StudentId == studentId && r.CourseId == courseId && r.SemesterId == semesterId);

    public async Task<Registration> AddAsync(Registration registration)
    {
        _context.Registrations.Add(registration);
        await _context.SaveChangesAsync();
        return registration;
    }
}