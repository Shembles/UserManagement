namespace UserManagement.Core.DTOs
{
    public class UpdateUserDto
    {
        public string Username { get; set; } = new("");
        public string Email { get; set; } = new("");
        public string FirstName { get; set; } = new("");
        public string LastName { get; set; } = new("");
        public bool IsActive { get; set; }
        public List<int> GroupIds { get; set; } = [];
    }
}
