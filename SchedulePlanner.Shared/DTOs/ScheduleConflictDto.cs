namespace SchedulePlanner.Shared.DTOs;

public class ScheduleConflictDto
{
    public bool HasConflict { get; set; }
    public string? ConflictMessage { get; set; }
    public List<ScheduleConflictItem>? Conflicts { get; set; }
}

public class ScheduleConflictItem
{
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? EntityId { get; set; }
    public string? EntityName { get; set; }
}