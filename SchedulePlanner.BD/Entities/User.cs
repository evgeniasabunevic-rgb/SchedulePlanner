namespace SchedulePlanner.BD.Entities;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Role { get; set; } = string.Empty;
    public int? GroupId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime RegistrationDate { get; set; }
    public string? Avatar { get; set; }

    // Navigation
    public virtual Group? Group { get; set; }
}