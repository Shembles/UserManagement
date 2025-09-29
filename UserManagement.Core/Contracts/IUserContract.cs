using UserManagement.Core.DTOs;
using UserManagement.Core.Entities;
using UserManagement.Infrastructure.ResultModels;

namespace UserManagement.Core.Contracts
{
    public interface IUserContract
    {
        Task<ResultListModel<UserDto>> GetAllUsersAsync();
        Task<ResultModel<UserDto?>> GetUserAsync(int id);
        Task<ResultModel<UserDto?>> CreateUserAsync(CreateUserDto createUserDto);
        Task<ResultModel<UserDto?>> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<ResultModel<bool>> DeleteUserAsync(int id);
        Task<int> GetUserCountAsync();
        Task<Dictionary<string, int>> GetUsersPerGroupCountAsync();
    }
}
