using UserManagement.Core.Entities;

namespace UserManagement.Core.Contracts
{
    public interface IPermissionContract
    {
        Task<List<Permission>> GetPermissionsAsync();
    }
}
