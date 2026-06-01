using System.ComponentModel.DataAnnotations;

namespace SchedulePlanner.BD.Entities;

public class Group
{
    [Key]
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int Course { get; set; }
    public string? Specialization { get; set; }
    public int? StudentCount { get; set; }
    public int? CuratorId { get; set; }
}