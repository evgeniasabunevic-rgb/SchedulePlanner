namespace SchedulePlanner.Shared.DTOs;

public class TeacherFreeHourDto
{
    public int FreeHourId { get; set; }
    public int TeacherId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public int TimeSlotId { get; set; }
    public bool IsPreferred { get; set; }
    public bool IsBlocked { get; set; }
}