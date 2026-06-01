using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchedulePlanner.BD.Entities;

[Table("ScheduleChangeLog")]
public class ScheduleChangeLog
{
    [Key]
    public int ChangeId { get; set; }
    public int ScheduleId { get; set; }
    public int UserId { get; set; }
    public string ChangeType { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime ChangeDate { get; set; }
    public string? Reason { get; set; }

    [ForeignKey("ScheduleId")]
    public virtual Schedule? Schedule { get; set; }

    [ForeignKey("UserId")]
    public virtual User? User { get; set; }
}