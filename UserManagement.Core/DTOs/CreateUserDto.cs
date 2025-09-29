namespace UserManagement.Core.DTOs
{
    public class CreateUserDto
    {
        public string Username { get; set; } = new("");
        public string Email { get; set; } = new("");
        public string FirstName { get; set; } = new("");
        public string LastName { get; set; } = new("");
        public List<int> GroupIds { get; set; } = [];
    }
}
