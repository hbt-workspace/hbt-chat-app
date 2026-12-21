using HBTChatApp.Models;
using System.Net.Http.Json;

namespace HBTChatApp.Services;

public class EmployeeRegistrationService
{
    private readonly HttpClient _httpClient;

    public EmployeeRegistrationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<UserModel> RegisterCurrentEmployeeAsync()
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException("Windows registration is currently supported only on Windows.");
        }

        string windowsUserName = Environment.UserName;

        var response = await _httpClient.PostAsync($"api/users/register?userName={Uri.EscapeDataString(windowsUserName)}", null
        );

        response.EnsureSuccessStatusCode();

        var user = await response.Content.ReadFromJsonAsync<UserModel>();

        return user ?? throw new Exception("Unable to retrieve employee information.");
    }

    public async Task<List<UserModel>> GetEmployeesAsync(int currentUserId)
    {
        var employees = await _httpClient.GetFromJsonAsync<List<UserModel>>(
            $"api/users?currentUserId={currentUserId}"
        );

        return employees ?? new List<UserModel>();
    }
}
