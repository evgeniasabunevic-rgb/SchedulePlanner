using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchedulePlanner.BD.Entities;

public class Schedule
{
    [Key]
    public int ScheduleId { get; set; }
    public int GroupId { get; set; }
    public int GroupDisciplineId { get; set; }
    public int TeacherId { get; set; }
    public int ClassroomId { get; set; }
    public int TimeSlotId { get; set; }
    public string LessonType { get; set; } = string.Empty;
    public string WeekType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int CreatedBy { get; set; }

    [ForeignKey("GroupId")]
    public virtual Group? Group { get; set; }

    [ForeignKey("TeacherId")]
    public virtual Teacher? Teacher { get; set; }

    [ForeignKey("ClassroomId")]
    public virtual Classroom? Classroom { get; set; }

    [ForeignKey("TimeSlotId")]
    public virtual TimeSlot? TimeSlot { get; set; }

    [ForeignKey("GroupDisciplineId")]
    public virtual GroupDiscipline? GroupDiscipline { get; set; }
}