namespace UserManagement.Core.Entities
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = new("");
        public string Description { get; set; } = new("");
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<UserGroup> UserGroups { get; set; } = [];
        public virtual ICollection<GroupPermission> GroupPermissions { get; set; } = [];
    }
}
