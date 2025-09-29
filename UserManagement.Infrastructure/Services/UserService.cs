using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Contracts;
using UserManagement.Core.DTOs;
using UserManagement.Core.Entities;
using UserManagement.Core.Enums;
using UserManagement.Infrastructure.Data;
using UserManagement.Infrastructure.ResultModels;

namespace UserManagement.Infrastructure.Services;

public class UserService(ApplicationDbContext context) : IUserContract
{
    private readonly ApplicationDbContext _context = context;

    public async Task<ResultListModel<UserDto>> GetAllUsersAsync()
    {
        try
        {
            var users = _context.Users
                .Include(u => u.UserGroups)
                .ThenInclude(ug => ug.Group)
                .OrderBy(u => u.Username)
                .AsQueryable();

            return new ResultListModel<UserDto>
            {
                Id = (int)EResponseCode.Success,
                ObjectList = await users.Select(u => new UserDto()
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    Groups = u.UserGroups.Select(ug => ug.Group.Name).ToList(),
                    GroupIds = u.UserGroups.Select(ug => ug.GroupId).ToList()
                }).ToListAsync(),
                Message = EResponseMessage.Success.ToString()
            };

        }
        catch (Exception ex)
        {
            return new ResultListModel<UserDto>
            {
                Id = (int)EResponseCode.Failed,
                ObjectList = [],
                Message = ex.Message
            };
        }
    }

    public async Task<ResultModel<UserDto?>> GetUserAsync(int id)
    {
        var user = await _context.Users
            .Include(u => u.UserGroups)
            .ThenInclude(ug => ug.Group)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user is null)
            return new ResultModel<UserDto?>
            {
                Id = (int)EResponseCode.Failed,
                Object = null,
                Message = $"User with ID {id} not found"
            };

        return new ResultModel<UserDto?>
        {
            Id = (int)EResponseCode.Success,
            Object = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                Groups = [.. user.UserGroups.Select(ug => ug.Group.Name)],
                GroupIds = [.. user.UserGroups.Select(ug => ug.GroupId)]
            },
            Message = EResponseMessage.Success.ToString()
        };
    }

    public async Task<ResultModel<UserDto?>> CreateUserAsync(CreateUserDto createUserDto)
    {

        try
        {
            if (await _context.Users.AnyAsync(u => u.Username == createUserDto.Username))
                return new ResultModel<UserDto?>
                {
                    Id = (int)EResponseCode.Failed,
                    Object = null,
                    Message = "Username already exists"
                };

            if (await _context.Users.AnyAsync(u => u.Email == createUserDto.Email))
                return new ResultModel<UserDto?>
                {
                    Id = (int)EResponseCode.Failed,
                    Object = null,
                    Message = "Email already exists"
                };

            var user = new User
            {
                Username = createUserDto.Username,
                Email = createUserDto.Email,
                FirstName = createUserDto.FirstName,
                LastName = createUserDto.LastName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            foreach (var groupId in createUserDto.GroupIds.Distinct())
            {
                if (await _context.Groups.AnyAsync(g => g.Id == groupId))
                {
                    _context.UserGroups.Add(new UserGroup
                    {
                        UserId = user.Id,
                        GroupId = groupId,
                        JoinedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();

            return await GetUserAsync(user.Id);
        }
        catch (Exception ex)
        {
            return new ResultModel<UserDto?>
            {
                Id = (int)EResponseCode.Failed,
                Object = null,
                Message = $"An error occurred while updating the user: {ex.Message}"
            };
        }
    }

    public async Task<ResultModel<UserDto?>> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
    {

        try
        {
            var existingUser = await _context.Users
                .Include(u => u.UserGroups)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (existingUser is null)
                return new ResultModel<UserDto?>
                {
                    Id = (int)EResponseCode.Failed,
                    Object = null,
                    Message = $"User with ID {id} not found"
                };

            if (await _context.Users.AnyAsync(u => u.Username == updateUserDto.Username && u.Id != id))
                return new ResultModel<UserDto?>
                {
                    Id = (int)EResponseCode.Failed,
                    Object = null,
                    Message = "Username already exists"
                };

            if (await _context.Users.AnyAsync(u => u.Email == updateUserDto.Email && u.Id != id))
                return new ResultModel<UserDto?>
                {
                    Id = (int)EResponseCode.Failed,
                    Object = null,
                    Message = "Email already exists"
                };

            existingUser.Username = updateUserDto.Username;
            existingUser.Email = updateUserDto.Email;
            existingUser.FirstName = updateUserDto.FirstName;
            existingUser.LastName = updateUserDto.LastName;
            existingUser.IsActive = updateUserDto.IsActive;
            existingUser.UpdatedAt = DateTime.UtcNow;

            existingUser.UserGroups.Clear();
            foreach (var groupId in updateUserDto.GroupIds.Distinct())
            {
                if (await _context.Groups.AnyAsync(g => g.Id == groupId))
                {
                    existingUser.UserGroups.Add(new UserGroup
                    {
                        UserId = existingUser.Id,
                        GroupId = groupId,
                        JoinedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();

            return await GetUserAsync(existingUser.Id);
        }
        catch (Exception ex)
        {
            return new ResultModel<UserDto?>
            {
                Id = (int)EResponseCode.Failed,
                Object = null,
                Message = $"An error occurred while updating the user: {ex.Message}"
            };
        }
    }

    public async Task<ResultModel<bool>> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return new ResultModel<bool>
            {
                Id = (int)EResponseCode.Failed,
                Object = false,
                Message = $"User with ID {id} not found"
            };

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return new ResultModel<bool>
        {
            Id = (int)EResponseCode.Success,
            Object = true,
            Message = "User deleted successfully"
        };
    }

    public async Task<int> GetUserCountAsync()
    {
        return await _context.Users.CountAsync();
    }

    public async Task<Dictionary<string, int>> GetUsersPerGroupCountAsync()
    {
        return await _context.Groups
            .Include(g => g.UserGroups)
            .Select(g => new { g.Name, g.UserGroups.Count })
            .ToDictionaryAsync(g => g.Name, g => g.Count);
    }
}