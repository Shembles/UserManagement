namespace UserManagement.Core.Entities
{
    public class GroupPermission
    {
        public int GroupId { get; set; }
        public virtual Group Group { get; set; } = null!;

        public int PermissionId { get; set; }
        public virtual Permission Permission { get; set; } = null!;

        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
    }
}
