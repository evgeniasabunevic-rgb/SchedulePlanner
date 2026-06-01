namespace SchedulePlanner.BD.Entities;

public class GroupDiscipline
{
    public int GroupDisciplineId { get; set; }
    public int GroupId { get; set; }
    public int DisciplineId { get; set; }
    public int TeacherId { get; set; }
    public int Semester { get; set; }
    public int TotalHours { get; set; }
    public int LectureHours { get; set; }
    public int PracticalHours { get; set; }
    public int LabHours { get; set; }

    // Navigation properties (ОБЯЗАТЕЛЬНО ДОБАВИТЬ)
    public virtual Group? Group { get; set; }
    public virtual Discipline? Discipline { get; set; }
    public virtual Teacher? Teacher { get; set; }
}