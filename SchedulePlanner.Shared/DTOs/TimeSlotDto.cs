namespace SchedulePlanner.Shared.DTOs;

public class TimeSlotDto
{
    public int TimeSlotId { get; set; }
    public int SlotNumber { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public string Display => $"{DayOfWeek} {SlotNumber} пара ({StartTime}-{EndTime})";
}