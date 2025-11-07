using BlazorApp3.Models;
using System.Text.Json;
using BCrypt.Net;
 

namespace BlazorApp3.Services
{
    public class UserService
    {
        private readonly string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Components", "Data", "users.json");

        public async Task<bool> RegisterUserAsync(User user)
        {
            var users = await LoadUsersAsync();
            if (users.Any(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase)))
                return false;

            // 🔐 Hash the password before saving
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            users.Add(user);
            await SaveUsersAsync(users);
            return true;
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var users = await LoadUsersAsync();
            var user = users.FirstOrDefault(u => u.Username == username);

            // 🔐 Verify password using BCrypt
            if (user == null) return false;

            return BCrypt.Net.BCrypt.Verify(password, user.Password);
        }

        public async Task<User?> GetUserAsync(string username)
        {
            var users = await LoadUsersAsync();
            return users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<List<User>> LoadUsersAsync()
        {
            if (!File.Exists(filePath))
                return new List<User>();

            var json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new();
        }

        private async Task SaveUsersAsync(List<User> users)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(filePath, json);
        }
    }
}
