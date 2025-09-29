namespace UserManagement.Core.DTOs
{
    public class GroupDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = new("");
        public string Description { get; set; } = new("");
    }
}
