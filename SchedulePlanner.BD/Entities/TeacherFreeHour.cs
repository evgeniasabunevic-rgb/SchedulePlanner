using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchedulePlanner.BD.Entities;

[Table("TeacherFreeHours")]
public class TeacherFreeHour
{
    [Key]
    public int FreeHourId { get; set; }
    public int TeacherId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public int TimeSlotId { get; set; }
    public bool IsPreferred { get; set; }
    public bool IsBlocked { get; set; }

    [ForeignKey("TeacherId")]
    public virtual Teacher? Teacher { get; set; }

    [ForeignKey("TimeSlotId")]
    public virtual TimeSlot? TimeSlot { get; set; }
}