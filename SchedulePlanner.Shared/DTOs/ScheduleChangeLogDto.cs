namespace SchedulePlanner.Shared.DTOs;

public class ScheduleChangeLogDto
{
    public int ChangeId { get; set; }
    public int ScheduleId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string ChangeType { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime ChangeDate { get; set; }
    public string? Reason { get; set; }

    // ДОБАВЛЕНО: название дисциплины для отображения в заявках/истории
    public string? DisciplineName { get; set; }
}