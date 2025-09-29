using FakeItEasy;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UserManagement.API.Controllers;
using UserManagement.Core.DTOs;
using UserManagement.Core.Entities;
using UserManagement.Core.Contracts;
using UserManagement.Infrastructure.ResultModels;

namespace UserManagement.Tests.Unit.Controllers;

public class UsersControllerTests
{
    private readonly IUserContract _userContract;
    private readonly IGroupContract _groupContract;
    private readonly IPermissionContract _permissionContract;
    private readonly ILogger<UsersController> _logger;
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _userContract = A.Fake<IUserContract>();
        _logger = A.Fake<ILogger<UsersController>>();
        _controller = new UsersController(_userContract, _groupContract, _permissionContract, _logger);
    }

    [Fact]
    public async Task GetUsers_ShouldReturnOkResultWithUsers()
    {
        // Arrange
        var users = new List<UserDto>
        {
            new() { Id = 1, Username = "user1", Email = "new@test.com" },
            new() { Id = 2, Username = "user2", Email = "new1@test.com" }
        };
        var resultList = new ResultListModel<UserDto> { Id = 1, ObjectList = users };

        A.CallTo(() => _userContract.GetAllUsersAsync()).Returns(Task.FromResult(resultList));

        // Act
        var result = await _controller.GetUsers();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(users);
    }

    [Fact]
    public async Task GetUser_WithValidId_ShouldReturnUser()
    {
        // Arrange
        var user = new UserDto { Id = 1, Username = "testuser", Email = "new@test.com" };

        var resultObject = new ResultModel<UserDto?> { Id = 1, Object = user };

        A.CallTo(() => _userContract.GetUserAsync(1)).Returns(Task.FromResult(resultObject));

        // Act
        var result = await _controller.GetUser(1);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(user);
    }

    [Fact]
    public async Task GetUser_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var resultObject = new ResultModel<UserDto?> { Object = null };
        A.CallTo(() => _userContract.GetUserAsync(10)).Returns(Task.FromResult(resultObject));

        // Act
        var result = await _controller.GetUser(10);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    //[Fact]
    //public async Task CreateUser_WithValidData_ShouldReturnCreatedResult()
    //{
    //    // Arrange
    //    var createUserDto = new CreateUserDto
    //    {
    //        Username = "newuser",
    //        Email = "new@test.com",
    //        GroupIds = [1]
    //    };

    //    var userDto = new UserDto
    //    {
    //        Id = 1,
    //        Username = "newuser",
    //        Email = "new@test.com"
    //    };

    //    var resultObject = new ResultModel<UserDto?> { Object = userDto };

    //    A.CallTo(() => _userContract.CreateUserAsync(createUserDto)
    //        .Returns((nameof(GetUsers_ShouldReturnOkResultWithUsers), new { id = userDto.Id }, userDto));

    //    // Act
    //    var result = await _controller.CreateUser(createUserDto);

    //    // Assert
    //    result.Result.Should().BeOfType<CreatedAtActionResult>();
    //    var createdResult = result.Result as CreatedAtActionResult;
    //    createdResult!.ActionName.Should().Be("GetUser");
    //    createdResult.RouteValues!["id"].Should().Be(1);
    //}

    [Fact]
    public async Task DeleteUser_WithValidId_ShouldReturnNoContent()
    {
        // Arrange
        var resultObject = new ResultModel<bool> { Object = true };
        A.CallTo(() => _userContract.DeleteUserAsync(1)).Returns(Task.FromResult(resultObject));

        // Act
        var result = await _controller.DeleteUser(1);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeleteUser_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var resultObject = new ResultModel<bool> { Object = false };
        A.CallTo(() => _userContract.DeleteUserAsync(10)).Returns(Task.FromResult(resultObject));

        // Act
        var result = await _controller.DeleteUser(10);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }
}