using System.ComponentModel.DataAnnotations;

namespace SchedulePlanner.BD.Entities;

public class Classroom
{
    [Key]
    public int ClassroomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string? Building { get; set; }
    public int Capacity { get; set; }
    public string RoomType { get; set; } = string.Empty;
    public bool HasProjector { get; set; }
    public bool HasComputer { get; set; }
}