namespace SchedulePlanner.BD.Entities;

public class ImportantDate
{
    public int DateId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DateType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? GroupId { get; set; }
    public string? Description { get; set; }
    public string? Color { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public virtual Group? Group { get; set; }
}