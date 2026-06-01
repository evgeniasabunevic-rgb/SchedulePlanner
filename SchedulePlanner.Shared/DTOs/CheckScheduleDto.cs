namespace SchedulePlanner.Shared.DTOs;

public class CheckScheduleDto
{
    public int GroupId { get; set; }
    public int TeacherId { get; set; }
    public int ClassroomId { get; set; }
    public int TimeSlotId { get; set; }
    public string WeekType { get; set; } = string.Empty;
    public string LessonType { get; set; } = string.Empty;
    public int ScheduleId { get; set; } = 0;
}

public class ScheduleConflictResponse
{
    public bool HasConflict { get; set; }
    public string? ConflictMessage { get; set; }
    public List<string>? Conflicts { get; set; }
}