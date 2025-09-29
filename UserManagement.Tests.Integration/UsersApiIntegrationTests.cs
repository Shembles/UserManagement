using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;
using System.Text;
using System.Text.Json;
using UserManagement.API;
using UserManagement.Core.DTOs;
using UserManagement.Core.Entities;
using UserManagement.Infrastructure.Data;
using Xunit;

namespace UserManagement.Tests.Integration;

public class UsersApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly IServiceScope _scope;
    private ApplicationDbContext _context;

    public UsersApiIntegrationTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid());
                    });
                });
            });

        _client = _factory.CreateClient();

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        _scope = _factory.Services.CreateScope();
        _context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        _context.Database.EnsureCreated();
        SeedTestData();
    }

    private void SeedTestData()
    {
        _context.Users.RemoveRange(_context.Users);
        _context.Groups.RemoveRange(_context.Groups);
        _context.Permissions.RemoveRange(_context.Permissions);
        _context.UserGroups.RemoveRange(_context.UserGroups);
        _context.GroupPermissions.RemoveRange(_context.GroupPermissions);
        _context.SaveChanges();

        var groups = new[]
        {
            new Group { Id = 1, Name = "Users", Description = "Regular users" },
            new Group { Id = 2, Name = "Admins", Description = "Administrators" },
            new Group { Id = 3, Name = "Managers", Description = "Management team" }
        };
        _context.Groups.AddRange(groups);
        _context.SaveChanges();

        var permissions = new[]
        {
            new Permission { Id = 1, Name = "Read", Code = "READ", Description = "Read user information" },
            new Permission { Id = 2, Name = "Write", Code = "WRITE", Description = "Create and update users" }
        };
        _context.Permissions.AddRange(permissions);
        _context.SaveChanges();

        var groupPermissions = new[]
        {
            new GroupPermission { GroupId = 2, PermissionId = 1 },
            new GroupPermission { GroupId = 2, PermissionId = 2 }
        };
        _context.GroupPermissions.AddRange(groupPermissions);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetUsers_ShouldReturnSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<List<UserDto>>(content, _jsonOptions);
        users.Should().NotBeNull();
        users.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateUser_WithValidData_ShouldReturnCreatedUser()
    {
        // Arrange
        var uniqueId = Guid.NewGuid().ToString()[..8];
        var createUserDto = new CreateUserDto
        {
            Username = $"testuser_{uniqueId}",
            Email = $"test_{uniqueId}@test.com",
            FirstName = "Test",
            LastName = "User",
            GroupIds = new List<int> { 1, 2 }
        };

        var content = new StringContent(
            JsonSerializer.Serialize(createUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseContent = await response.Content.ReadAsStringAsync();
        var createdUser = JsonSerializer.Deserialize<UserDto>(responseContent, _jsonOptions);

        createdUser.Should().NotBeNull();
        createdUser.Id.Should().BeGreaterThan(0);
        createdUser.Username.Should().Be(createUserDto.Username);
        createdUser.Email.Should().Be(createUserDto.Email);
        createdUser.FirstName.Should().Be(createUserDto.FirstName);
        createdUser.LastName.Should().Be(createUserDto.LastName);
        createdUser.IsActive.Should().BeTrue();
        createdUser.Groups.Should().Contain("Users");
        createdUser.Groups.Should().Contain("Admins");
    }

    [Fact]
    public async Task CreateUser_WithDuplicateUsername_ShouldReturnBadRequest()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "duplicateuser",
            Email = "test1@test.com",
            GroupIds = new List<int> { 1 }
        };

        var content = new StringContent(
            JsonSerializer.Serialize(createUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        await _client.PostAsync("/api/users", content);

        var duplicateUserDto = new CreateUserDto
        {
            Username = "duplicateuser",
            Email = "test2@test.com",
            GroupIds = new List<int> { 1 }
        };

        var duplicateContent = new StringContent(
            JsonSerializer.Serialize(duplicateUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/users", duplicateContent);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateUser_WithDuplicateEmail_ShouldReturnBadRequest()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "user1",
            Email = "duplicate@test.com",
            GroupIds = new List<int> { 1 }
        };

        var content = new StringContent(
            JsonSerializer.Serialize(createUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        await _client.PostAsync("/api/users", content);

        var duplicateUserDto = new CreateUserDto
        {
            Username = "user2",
            Email = "duplicate@test.com",
            GroupIds = new List<int> { 1 }
        };

        var duplicateContent = new StringContent(
            JsonSerializer.Serialize(duplicateUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/users", duplicateContent);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetUser_WithExistingId_ShouldReturnUser()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "testuser",
            Email = "test@test.com",
            FirstName = "Test",
            LastName = "User",
            GroupIds = new List<int> { 1 }
        };

        var createContent = new StringContent(
            JsonSerializer.Serialize(createUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        var createResponse = await _client.PostAsync("/api/users", createContent);
        var createdUser = JsonSerializer.Deserialize<UserDto>(
            await createResponse.Content.ReadAsStringAsync(), _jsonOptions);

        // Act
        var response = await _client.GetAsync($"/api/users/{createdUser.Id}");

        // Assert
        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var user = JsonSerializer.Deserialize<UserDto>(content, _jsonOptions);

        user.Should().NotBeNull();
        user.Id.Should().Be(createdUser.Id);
        user.Username.Should().Be("testuser");
        user.Email.Should().Be("test@test.com");
        user.Groups.Should().Contain("Users");
    }

    [Fact]
    public async Task GetUser_WithNonExistentId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/users/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateUser_WithValidData_ShouldReturnUpdatedUser()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "originaluser",
            Email = "original@test.com",
            FirstName = "Original",
            LastName = "User",
            GroupIds = new List<int> { 1 }
        };

        var createContent = new StringContent(
            JsonSerializer.Serialize(createUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        var createResponse = await _client.PostAsync("/api/users", createContent);
        var createdUser = JsonSerializer.Deserialize<UserDto>(
            await createResponse.Content.ReadAsStringAsync(), _jsonOptions);

        var updateUserDto = new UpdateUserDto
        {
            Username = "updateduser",
            Email = "updated@test.com",
            FirstName = "Updated",
            LastName = "Name",
            IsActive = false,
            GroupIds = new List<int> { 2, 3 }
        };

        var updateContent = new StringContent(
            JsonSerializer.Serialize(updateUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PutAsync($"/api/users/{createdUser.Id}", updateContent);

        // Assert
        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseContent = await response.Content.ReadAsStringAsync();
        var updatedUser = JsonSerializer.Deserialize<UserDto>(responseContent, _jsonOptions);

        updatedUser.Should().NotBeNull();
        updatedUser.Id.Should().Be(createdUser.Id);
        updatedUser.Username.Should().Be("updateduser");
        updatedUser.Email.Should().Be("updated@test.com");
        updatedUser.FirstName.Should().Be("Updated");
        updatedUser.LastName.Should().Be("Name");
        updatedUser.IsActive.Should().BeFalse();
        updatedUser.Groups.Should().Contain("Admins");
        updatedUser.Groups.Should().Contain("Managers");
        updatedUser.Groups.Should().NotContain("Users");
    }

    [Fact]
    public async Task UpdateUser_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        var updateUserDto = new UpdateUserDto
        {
            Username = "nonexistent",
            Email = "nonexistent@test.com"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(updateUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PutAsync("/api/users/99999", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteUser_WithValidId_ShouldReturnNoContent()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "todelete",
            Email = "delete@test.com",
            GroupIds = new List<int> { 1 }
        };

        var createContent = new StringContent(
            JsonSerializer.Serialize(createUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        var createResponse = await _client.PostAsync("/api/users", createContent);
        var createdUser = JsonSerializer.Deserialize<UserDto>(
            await createResponse.Content.ReadAsStringAsync(), _jsonOptions);

        // Act
        var response = await _client.DeleteAsync($"/api/users/{createdUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetAsync($"/api/users/{createdUser.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteUser_WithNonExistentId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.DeleteAsync("/api/users/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetUserCount_ShouldReturnValidCount()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "countuser",
            Email = "count@test.com",
            GroupIds = new List<int>()
        };

        var createContent = new StringContent(
            JsonSerializer.Serialize(createUserDto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        await _client.PostAsync("/api/users", createContent);

        // Act
        var response = await _client.GetAsync("/api/users/count");

        // Assert
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var count = JsonSerializer.Deserialize<int>(content, _jsonOptions);

        count.Should().Be(1);
    }

    [Fact]
    public async Task GetUsersPerGroupCount_ShouldReturnValidData()
    {
        // Arrange
        var user1Dto = new CreateUserDto
        {
            Username = "user1",
            Email = "user1@test.com",
            GroupIds = new List<int> { 1, 2 }
        };

        var user2Dto = new CreateUserDto
        {
            Username = "user2",
            Email = "user2@test.com",
            GroupIds = new List<int> { 1 }
        };

        var user1Content = new StringContent(
            JsonSerializer.Serialize(user1Dto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        var user2Content = new StringContent(
            JsonSerializer.Serialize(user2Dto, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        await _client.PostAsync("/api/users", user1Content);
        await _client.PostAsync("/api/users", user2Content);

        // Act
        var response = await _client.GetAsync("/api/users/group-counts");

        // Assert
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var groupCounts = JsonSerializer.Deserialize<Dictionary<string, int>>(content, _jsonOptions);

        groupCounts.Should().NotBeNull();
        groupCounts.Should().ContainKey("Users");
        groupCounts["Users"].Should().Be(2);
        groupCounts.Should().ContainKey("Admins");
        groupCounts["Admins"].Should().Be(1);
    }

    [Fact]
    public async Task GetGroups_ShouldReturnSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/groups");

        // Assert
        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var groups = JsonSerializer.Deserialize<List<GroupDto>>(content, _jsonOptions);

        groups.Should().NotBeNull();
        groups.Should().HaveCount(3);
        groups.Should().Contain(g => g.Name == "Users");
        groups.Should().Contain(g => g.Name == "Admins");
        groups.Should().Contain(g => g.Name == "Managers");
    }

    public void Dispose()
    {
        _context?.Database.EnsureDeleted();
        _client?.Dispose();
        _scope?.Dispose();
        _context?.Dispose();
        _factory?.Dispose();
    }
}