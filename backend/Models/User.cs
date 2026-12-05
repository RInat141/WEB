namespace backend.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public short RoleId { get; set; }
    public UserRole Role { get; set; } = null!;
    
    // Новые поля для ЛР11:
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}