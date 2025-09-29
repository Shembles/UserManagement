using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UserManagement.Core.DTOs;
using UserManagement.Core.Entities;

namespace UserManagement.Web.Controllers;

public class HomeController(IHttpClientFactory httpClientFactory) : Controller
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("UserAPI");

    public async Task<IActionResult> Index()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/users");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var users = JsonSerializer.Deserialize<List<UserDto>>(content, _jsonOptions);
                return View(users ?? []);
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"An error occurred: {ex.Message}";
        }

        return View(new List<UserDto>());
    }

    public async Task<IActionResult> Create()
    {
        await LoadGroupsViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto createUserDto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/users", createUserDto, _jsonOptions);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Error creating user: {errorContent}");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error creating user. Please try again.");
                ViewBag.Error = $"An error occurred: {ex.Message}";
            }
        }

        await LoadGroupsViewBag();
        return View(createUserDto);
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/users/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<UserDto>(content, _jsonOptions);

                if (user is not null)
                {
                    await LoadGroupsViewBag();

                    var updateUserDto = new UpdateUserDto
                    {
                        Username = user.Username,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        IsActive = user.IsActive,
                        GroupIds = user.GroupIds
                    };

                    ViewBag.UserId = id;
                    return View(updateUserDto);
                }
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"An error occurred: {ex.Message}";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateUserDto updateUserDto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/users/{id}", updateUserDto, _jsonOptions);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Error updating user: {errorContent}");
                }

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error updating user. Please try again.");
                ViewBag.Error = $"An error occurred: {ex.Message}";
            }
        }

        await LoadGroupsViewBag();
        ViewBag.UserId = id;
        return View(updateUserDto);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _httpClient.DeleteAsync($"api/users/{id}");
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"An error occurred: {ex.Message}";
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Statistics()
    {
        try
        {
            var countResponse = await _httpClient.GetAsync("api/users/count");
            var groupsResponse = await _httpClient.GetAsync("api/users/group-counts");

            if (countResponse.IsSuccessStatusCode && groupsResponse.IsSuccessStatusCode)
            {
                var countContent = await countResponse.Content.ReadAsStringAsync();
                var groupsContent = await groupsResponse.Content.ReadAsStringAsync();

                ViewBag.UserCount = JsonSerializer.Deserialize<int>(countContent, _jsonOptions);
                ViewBag.GroupCounts = JsonSerializer.Deserialize<Dictionary<string, int>>(groupsContent, _jsonOptions);
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"An error occurred: {ex.Message}";
        }

        return View();
    }

    private async Task LoadGroupsViewBag()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/users/groups");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var groups = JsonSerializer.Deserialize<List<GroupDto>>(content, _jsonOptions);
                ViewBag.Groups = groups ?? [];
            }
        }
        catch (Exception ex)
        {
            ViewBag.Groups = new List<GroupDto>();
            ViewBag.Error = $"An error occurred: {ex.Message}";
        }
    }
}