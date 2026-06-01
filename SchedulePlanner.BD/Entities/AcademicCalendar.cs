using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchedulePlanner.BD.Entities;

[Table("AcademicCalendar")]
public class AcademicCalendar
{
    [Key]
    public int CalendarId { get; set; }
    public int WeekNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string WeekType { get; set; } = string.Empty;
    public bool IsHoliday { get; set; }
    public string? Notes { get; set; }
}