using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Entities;

namespace UserManagement.Infrastructure.Data.Migrations;

public static class SeedData
{
    public static async Task Initialize(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Permissions.AnyAsync())
        {
            var permissions = new[]
            {
                new Permission { Name = "Read", Code = "READ", Description = "Read user information" },
                new Permission { Name = "Write", Code = "WRITE", Description = "Create and update users" },
                new Permission { Name = "Delete", Code = "DELETE", Description = "Delete users" },
                new Permission { Name = "Group Management", Code = "GROUP_MGMT", Description = "Manage groups and permissions" },
                new Permission { Name = "Admin Access", Code = "ADMIN_ACCESS", Description = "Full administrative access" }
            };

            await context.Permissions.AddRangeAsync(permissions);
            await context.SaveChangesAsync();
        }

        if (!await context.Groups.AnyAsync())
        {
            var groups = new[]
            {
                new Group { Name = "Users", Description = "Regular users" },
                new Group { Name = "Managers", Description = "Management team" },
                new Group { Name = "Administrators", Description = "System administrators" },
                new Group { Name = "Guests", Description = "Guest users with limited access" }
            };

            await context.Groups.AddRangeAsync(groups);
            await context.SaveChangesAsync();

            var adminGroup = await context.Groups.FirstAsync(g => g.Name == "Administrators");
            var allPermissions = await context.Permissions.ToListAsync();

            var groupPermissions = allPermissions.Select(p => new GroupPermission
            {
                GroupId = adminGroup.Id,
                PermissionId = p.Id
            });

            await context.GroupPermissions.AddRangeAsync(groupPermissions);
            await context.SaveChangesAsync();
        }
    }
}