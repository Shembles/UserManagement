using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Contracts;
using UserManagement.Core.DTOs;
using UserManagement.Infrastructure.Data;

namespace UserManagement.Infrastructure.Services
{
    public class GroupService(ApplicationDbContext context) : IGroupContract
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<List<GroupDto>> GetGroupsAsync()
        {
            return await _context.Groups
                .OrderBy(g => g.Name)
                .Select(g => new GroupDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description
                })
                .ToListAsync();
        }
    }
}
