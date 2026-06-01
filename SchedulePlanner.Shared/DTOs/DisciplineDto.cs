namespace SchedulePlanner.Shared.DTOs;

public class DisciplineDto
{
    public int DisciplineId { get; set; }
    public string DisciplineCode { get; set; } = string.Empty;
    public string DisciplineName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int TotalHours { get; set; }
    public int LectureHours { get; set; }
    public int PracticalHours { get; set; }
    public int LabHours { get; set; }
    public string ControlForm { get; set; } = string.Empty;
    public int Semester { get; set; }
}