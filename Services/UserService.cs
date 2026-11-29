using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Work_time_system.Models;

namespace Work_time_system.Services
{
    public class UserService
    {
        private readonly string _filePath = "users.json";

        public List<User> LoadUsers()
        {
            if (!File.Exists(_filePath))
            {
                var defaultUsers = new List<User>
                {
                    new User { Id = 1, Login = "admin", Password = "admin123", FullName = "Администратор", Role = UserRole.Admin, DepartmentId = 0 },
                    new User { Id = 2, Login = "hr", Password = "hr123", FullName = "Иванов И.И.", Role = UserRole.HR, DepartmentId = 0 },
                    new User { Id = 3, Login = "emp", Password = "emp123", FullName = "Петров П.П.", Role = UserRole.Employee, DepartmentId = 1 }
                };
                SaveUsers(defaultUsers);
                return defaultUsers;
            }

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<User>>(json);
        }

        public void SaveUsers(List<User> users)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(users, options);
            File.WriteAllText(_filePath, json);
        }
    }
}