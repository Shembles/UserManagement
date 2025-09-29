using Microsoft.AspNetCore.Mvc;
using System.Net;
using UserManagement.Core.Contracts;
using UserManagement.Core.DTOs;
using UserManagement.Core.Entities;
using UserManagement.Core.Enums;

namespace UserManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserContract userContract, IGroupContract groupContract, IPermissionContract permissionContract, ILogger<UsersController> logger) : ControllerBase
{
    private readonly IUserContract _userContract = userContract;
    private readonly IGroupContract _groupContract = groupContract;
    private readonly IPermissionContract _permissionContract = permissionContract;
    private readonly ILogger<UsersController> _logger = logger;

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetUsers()
    {
        try
        {
            var users = await _userContract.GetAllUsersAsync();

            if (users.Id != (int)EResponseCode.Success)
            {
                _logger.LogError("Error retrieving users: {ErrorMessage}", users.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, EResponseMessage.InternalServerError);
            }

            return Ok(users.ObjectList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users");
            return StatusCode((int)HttpStatusCode.InternalServerError, EResponseMessage.InternalServerError);
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        try
        {
            var user = await _userContract.GetUserAsync(id);
            if (user.Object is null)
                return NotFound(user.Message);

            return Ok(user.Object);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", id);
            return StatusCode((int)HttpStatusCode.InternalServerError, EResponseMessage.InternalServerError);
        }
    }

    [HttpPost]
    public async Task<ActionResult<User>> CreateUser([FromBody] CreateUserDto createUserDto)
    {
        try
        {
            var user = await _userContract.CreateUserAsync(createUserDto);
            if (user.Id == (int)EResponseCode.Success && user.Object is not null)
                return CreatedAtAction(nameof(GetUser), new { id = user.Object.Id }, user.Object);

            return BadRequest(user.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode((int)HttpStatusCode.InternalServerError, EResponseMessage.InternalServerError);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<User>> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
    {
        try
        {
            var user = await _userContract.UpdateUserAsync(id, updateUserDto);
            if (user.Object is null)
                return NotFound(user.Message);

            return Ok(user.Object);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return StatusCode((int)HttpStatusCode.InternalServerError, EResponseMessage.InternalServerError);
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        try
        {
            var result = await _userContract.DeleteUserAsync(id);
            if (!result.Object) return NotFound(result.Message);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", id);
            return StatusCode((int)HttpStatusCode.InternalServerError, EResponseMessage.InternalServerError);
        }
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetUserCount()
    {
        try
        {
            var count = await _userContract.GetUserCountAsync();
            return Ok(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user count");
            return StatusCode((int)HttpStatusCode.InternalServerError, EResponseMessage.InternalServerError);
        }
    }

    [HttpGet("group-counts")]
    public async Task<ActionResult<Dictionary<string, int>>> GetUsersPerGroupCount()
    {
        try
        {
            var counts = await _userContract.GetUsersPerGroupCountAsync();
            return Ok(counts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting group counts");
            return StatusCode((int)HttpStatusCode.InternalServerError, EResponseMessage.InternalServerError);
        }
    }

    [HttpGet("groups")]
    public async Task<ActionResult<List<GroupDto>>> GetGroups()
    {
        try
        {
            var groups = await _groupContract.GetGroupsAsync();
            return Ok(groups);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving groups");
            return StatusCode((int)HttpStatusCode.InternalServerError, "Error retrieving groups");
        }
    }

    [HttpGet("permissions")]
    public async Task<ActionResult<List<Permission>>> GetPermissions()
    {
        try
        {
            var permissions = await _permissionContract.GetPermissionsAsync();
            return Ok(permissions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving permissions");
            return StatusCode((int)HttpStatusCode.InternalServerError, "Error retrieving permissions");
        }
    }
}