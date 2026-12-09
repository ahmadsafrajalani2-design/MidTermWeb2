using System.ComponentModel.DataAnnotations;

namespace MidTermWeb2.BLL.DTOs;

public class RegisterStudentDto
{
    [Range(1, int.MaxValue, ErrorMessage = "StudentId must be greater than 0.")]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CourseId must be greater than 0.")]
    public int CourseId { get; set; }
}