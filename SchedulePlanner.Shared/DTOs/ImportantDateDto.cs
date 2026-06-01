public class ImportantDateDto
{
    public int DateId { get; set; }
    public string Title { get; set; } = "";
    public string DateType { get; set; } = "";
    public DateTime StartDate { get; set; }  // НЕ DateTime?
    public DateTime EndDate { get; set; }    // НЕ DateTime?
    public int? GroupId { get; set; }
    public string Description { get; set; } = "";
    public string Color { get; set; } = "";
    public bool IsActive { get; set; }
}