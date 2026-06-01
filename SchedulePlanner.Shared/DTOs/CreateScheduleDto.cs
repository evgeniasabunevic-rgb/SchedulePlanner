namespace SchedulePlanner.Shared.DTOs;

public class CreateScheduleDto
{
    public int GroupId { get; set; }
    public int GroupDisciplineId { get; set; }
    public int TeacherId { get; set; }
    public int ClassroomId { get; set; }
    public int TimeSlotId { get; set; }
    public string LessonType { get; set; } = string.Empty;
    public string WeekType { get; set; } = string.Empty;
    public string? Reason { get; set; }
}