namespace SchedulePlanner.Shared.DTOs;

public class GradeTypeDto
{
    public int GradeTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public int MinValue { get; set; }
    public int MaxValue { get; set; }
}