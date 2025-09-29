using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Entities;
using UserManagement.Core.DTOs;
using UserManagement.Infrastructure.Data;
using UserManagement.Infrastructure.Services;

namespace UserManagement.Tests.Unit.Services;

public class UserServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _userService = new UserService(_context);

        SeedTestData();
    }

    private void SeedTestData()
    {
        var groups = new[]
        {
            new Group { Id = 1, Name = "Users", Description = "Regular users" },
            new Group { Id = 2, Name = "Admins", Description = "Administrators" }
        };

        var permissions = new[]
        {
            new Permission { Id = 1, Name = "Read", Code = "READ", Description = "Read user information" }
        };

        _context.Groups.AddRange(groups);
        _context.Permissions.AddRange(permissions);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetUsersAsync_ShouldReturnAllUsers()
    {
        // Arrange
        var users = new[]
        {
            new User { Username = "user1", Email = "user1@test.com" },
            new User { Username = "user2", Email = "user2@test.com" }
        };

        _context.Users.AddRange(users);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetAllUsersAsync();

        // Assert
        result.ObjectList.Should().HaveCount(2);
        result.ObjectList.Should().Contain(u => u.Username == "user1");
        result.ObjectList.Should().Contain(u => u.Username == "user2");
        result.ObjectList.All(u => u is UserDto).Should().BeTrue();
    }

    [Fact]
    public async Task GetUserAsync_WithValidId_ShouldReturnUser()
    {
        // Arrange
        var user = new User { Username = "testuser", Email = "test@test.com" };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUserAsync(user.Id);

        // Assert
        result.Object.Should().NotBeNull();
        result.Object.Should().BeOfType<UserDto>();
        result.Object.Username.Should().Be("testuser");
        result.Object.Email.Should().Be("test@test.com");
    }

    [Fact]
    public async Task GetUserAsync_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var result = await _userService.GetUserAsync(10);

        // Assert
        result.Object.Should().BeNull();
    }

    [Fact]
    public async Task CreateUserAsync_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "newuser",
            Email = "new@test.com",
            GroupIds = [1]
        };

        // Act
        var result = await _userService.CreateUserAsync(createUserDto);

        // Assert
        result.Object.Should().NotBeNull();
        result.Object.Should().BeOfType<UserDto>();
        result.Object.Id.Should().BeGreaterThan(0);
        result.Object.Username.Should().Be("newuser");
        result.Object.Groups.Should().Contain("Users");
    }

    [Fact]
    public async Task UpdateUserAsync_WithValidData_ShouldUpdateUser()
    {
        // Arrange
        var user = new User { Username = "olduser", Email = "old@test.com" };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var updateUserDto = new UpdateUserDto
        {
            Username = "updateduser",
            Email = "updated@test.com",
            FirstName = "Updated",
            LastName = "User",
            IsActive = false,
            GroupIds = [2]
        };

        // Act
        var result = await _userService.UpdateUserAsync(user.Id, updateUserDto);

        // Assert
        result.Object.Should().NotBeNull();
        result.Object.Username.Should().Be("updateduser");
        result.Object.Email.Should().Be("updated@test.com");
        result.Object.FirstName.Should().Be("Updated");
        result.Object.LastName.Should().Be("User");
        result.Object.IsActive.Should().BeFalse();
        result.Object.Groups.Should().Contain("Admins");
    }

    [Fact]
    public async Task DeleteUserAsync_WithValidId_ShouldReturnTrue()
    {
        // Arrange
        var user = new User { Username = "todelete", Email = "delete@test.com" };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.DeleteUserAsync(user.Id);

        // Assert
        result.Object.Should().BeTrue();
        (await _context.Users.FindAsync(user.Id)).Should().BeNull();
    }

    [Fact]
    public async Task DeleteUserAsync_WithInvalidId_ShouldReturnFalse()
    {
        // Act
        var result = await _userService.DeleteUserAsync(10);

        // Assert
        result.Object.Should().BeFalse();
    }

    [Fact]
    public async Task GetUserCountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var users = new[]
        {
            new User { Username = "user1", Email = "user1@test.com" },
            new User { Username = "user2", Email = "user2@test.com" }
        };

        _context.Users.AddRange(users);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUserCountAsync();

        // Assert
        result.Should().Be(2);
    }

    [Fact]
    public async Task GetUsersPerGroupCountAsync_ShouldReturnCorrectCounts()
    {
        // Arrange
        var user1 = new User { Username = "user1", Email = "user1@test.com" };
        var user2 = new User { Username = "user2", Email = "user2@test.com" };

        _context.Users.AddRange(user1, user2);
        await _context.SaveChangesAsync();

        _context.UserGroups.AddRange(
            new UserGroup { UserId = user1.Id, GroupId = 1 },
            new UserGroup { UserId = user2.Id, GroupId = 1 },
            new UserGroup { UserId = user2.Id, GroupId = 2 }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUsersPerGroupCountAsync();

        // Assert
        result.Should().HaveCount(2);
        result["Users"].Should().Be(2);
        result["Admins"].Should().Be(1);
    }

    [Fact]
    public async Task CreateUserAsync_WithNonExistentGroup_ShouldIgnoreInvalidGroups()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "testuser",
            Email = "test@test.com",
            GroupIds = [1, 10]
        };

        // Act
        var result = await _userService.CreateUserAsync(createUserDto);

        // Assert
        result.Object.Should().NotBeNull();
        result.Object.Groups.Should().Contain("Users");
        result.Object.Groups.Should().NotContain("NonExistent");
    }

    [Fact]
    public void Dispose()
    {
        _context?.Dispose();
    }
}