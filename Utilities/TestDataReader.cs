using System.Text.Json;

namespace SeleniumBDDFramework.Utilities;

public class UserCredentials
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public static class TestDataReader
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static T Read<T>(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Test data file not found: {path}");

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<T>(json, JsonOptions)
               ?? throw new InvalidOperationException($"Could not deserialize {fileName}");
    }

    public static UserCredentials GetUser(string key)
    {
        var users = Read<Dictionary<string, UserCredentials>>("LoginData.json");
        return users.TryGetValue(key, out var user)
            ? user
            : throw new KeyNotFoundException($"No user '{key}' in LoginData.json");
    }
}
