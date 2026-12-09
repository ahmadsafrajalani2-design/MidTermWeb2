namespace MidTermWeb2.BLL.DTOs;

public class RegistrationResponseDto
{
    public int RegistrationId { get; set; }
    public DateTime RegisteredOn { get; set; }

    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;

    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public int CourseCredits { get; set; }

    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = string.Empty;
    public DateTime SemesterStartDate { get; set; }
    public DateTime SemesterEndDate { get; set; }
}