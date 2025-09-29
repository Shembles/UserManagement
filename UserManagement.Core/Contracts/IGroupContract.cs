using UserManagement.Core.DTOs;

namespace UserManagement.Core.Contracts
{
    public interface IGroupContract
    {
        Task<List<GroupDto>> GetGroupsAsync();
    }
}
