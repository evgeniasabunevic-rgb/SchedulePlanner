namespace SchedulePlanner.BD.Entities;

public class Grade
{
    public int GradeId { get; set; }
    public int StudentId { get; set; }
    public int ScheduleId { get; set; }
    public int TeacherId { get; set; }
    public int GradeTypeId { get; set; }
    public int? GradeValue { get; set; }
    public int? Points { get; set; }
    public string Attendance { get; set; } = "Был";
    public string? Comment { get; set; }
    public DateTime Date { get; set; }
    public bool IsFinal { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual User? Student { get; set; }
    public virtual Schedule? Schedule { get; set; }
    public virtual Teacher? Teacher { get; set; }
    public virtual GradeType? GradeType { get; set; }
}