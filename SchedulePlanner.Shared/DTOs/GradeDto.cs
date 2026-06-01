namespace SchedulePlanner.Shared.DTOs;

public class GradeDto
{
    public int GradeId { get; set; }
    public int StudentId { get; set; }
    public int ScheduleId { get; set; }
    public int TeacherId { get; set; }
    public int GradeTypeId { get; set; }
    public int? GradeValue { get; set; }
    public int? Points { get; set; }
    public string Attendance { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public DateTime Date { get; set; }
    public bool IsFinal { get; set; }
    public DateTime CreatedAt { get; set; }

    // Для отображения
    public string? DisciplineName { get; set; }
    public string? GradeTypeName { get; set; }
    public string? TeacherName { get; set; }  // <-- ДОБАВИТЬ ЭТУ СТРОКУ
}