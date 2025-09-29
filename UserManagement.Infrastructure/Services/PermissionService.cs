using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Contracts;
using UserManagement.Core.Entities;
using UserManagement.Infrastructure.Data;

namespace UserManagement.Infrastructure.Services
{
    public class PermissionService(ApplicationDbContext context) : IPermissionContract
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<List<Permission>> GetPermissionsAsync()
        {
            return await _context.Permissions
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}
