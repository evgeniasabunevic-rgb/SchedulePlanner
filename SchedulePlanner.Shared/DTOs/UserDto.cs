// В файле UserDto.cs должно быть так:
public class UserDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Role { get; set; } = string.Empty;
    public int? GroupId { get; set; }
    public string? GroupName { get; set; }
    public bool IsActive { get; set; }
    public DateTime RegistrationDate { get; set; }  // Это НЕ nullable
    public string? Avatar { get; set; }
    public string? Password { get; set; }  // Для создания/редактирования
}