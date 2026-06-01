namespace SchedulePlanner.BD.Entities;

public class GradeType
{
    public int GradeTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public decimal Weight { get; set; } = 1.0m;
    public int MinValue { get; set; } = 2;
    public int MaxValue { get; set; } = 5;
}