using System.ComponentModel.DataAnnotations;

namespace SchedulePlanner.BD.Entities;

public class TimeSlot
{
    [Key]
    public int TimeSlotId { get; set; }
    public int SlotNumber { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
}