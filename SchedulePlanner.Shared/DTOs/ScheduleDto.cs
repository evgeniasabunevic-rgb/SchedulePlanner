namespace SchedulePlanner.Shared.DTOs;

public class ScheduleDto
{
    public int ScheduleId { get; set; }
    public int GroupId { get; set; }
    public string? GroupName { get; set; }
    public int GroupDisciplineId { get; set; }
    public string? DisciplineName { get; set; }
    public int TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public int ClassroomId { get; set; }
    public string? ClassroomNumber { get; set; }
    public int TimeSlotId { get; set; }
    public string? TimeSlotDisplay { get; set; }
    public string LessonType { get; set; } = string.Empty;
    public string WeekType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int CreatedBy { get; set; }
    public int SlotNumber { get; set; }
    public string? DayOfWeek { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
}