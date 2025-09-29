namespace UserManagement.Core.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = new("");
    public string Email { get; set; } = new("");
    public string FirstName { get; set; } = new("");
    public string LastName { get; set; } = new("");
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<string> Groups { get; set; } = [];
    public List<int> GroupIds { get; set; } = [];
}