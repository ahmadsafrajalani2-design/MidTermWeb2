using MidTermWeb2.DAL.Entities;

namespace MidTermWeb2.DAL.Repositories;

public interface IRegistrationRepository
{
    Task<Student?> GetStudentByIdAsync(int studentId);
    Task<Course?> GetCourseByIdAsync(int courseId);
    Task<Semester?> GetSemesterByDateAsync(DateTime date);
    Task<bool> RegistrationExistsAsync(int studentId, int courseId, int semesterId);
    Task<Registration> AddAsync(Registration registration);
}