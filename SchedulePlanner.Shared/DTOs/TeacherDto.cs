namespace SchedulePlanner.Shared.DTOs;

public class TeacherDto
{
    public int TeacherId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? AcademicDegree { get; set; }
    public string? Position { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public decimal MaxWeeklyHours { get; set; }
    public string? Username { get; set; }
}