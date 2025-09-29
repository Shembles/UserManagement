namespace UserManagement.Core.Entities
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; } = new("");
        public string Description { get; set; } = new("");
        public string Code { get; set; } = new("");

        public virtual ICollection<GroupPermission> GroupPermissions { get; set; } = [];
    }
}
