using System.ComponentModel.DataAnnotations;

namespace SchedulePlanner.BD.Entities;

public class Department
{
    [Key]
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? HeadOfDepartment { get; set; }
}