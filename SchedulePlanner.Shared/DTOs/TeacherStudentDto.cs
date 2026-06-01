namespace SchedulePlanner.Shared.DTOs;

public class TeacherStudentDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int? GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
}