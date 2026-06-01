using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchedulePlanner.BD.Entities;

public class Discipline
{
    [Key]
    public int DisciplineId { get; set; }
    public string DisciplineCode { get; set; } = string.Empty;
    public string DisciplineName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int TotalHours { get; set; }
    public int LectureHours { get; set; }
    public int PracticalHours { get; set; }
    public int LabHours { get; set; }
    public string ControlForm { get; set; } = string.Empty;
    public int Semester { get; set; }

    [ForeignKey("DepartmentId")]
    public virtual Department? Department { get; set; }
}