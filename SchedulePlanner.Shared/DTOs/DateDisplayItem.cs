namespace SchedulePlanner.Models;

public class DateDisplayItem
{
    public int DateId { get; set; }
    public string Title { get; set; } = "";
    public string DateType { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string ColorCode { get; set; } = "#6B7280";  // hex-строка, без зависимости от MAUI
    public bool HasGroup { get; set; }
    public string GroupName { get; set; } = "";
}