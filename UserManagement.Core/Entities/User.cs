namespace UserManagement.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = new("");
        public string Email { get; set; } = new("");
        public string FirstName { get; set; } = new("");
        public string LastName { get; set; } = new("");
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<UserGroup> UserGroups { get; set; } = [];
    }
}