using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            // 1. Системный администратор
            new User {
                Id = 1,
                Login = "admin",
                Password = "admin123",
                FullName = "Администратор Системы",
                Role = UserRole.Admin,
                DepartmentId = 0
            },

            // 2. HR-специалист
            new User {
                Id = 2,
                Login = "hr",
                Password = "hr123",
                FullName = "Отдел кадров",
                Role = UserRole.HR,
                DepartmentId = 0
            },

            // 3. Руководитель организации
            new User {
                Id = 3,
                Login = "director",
                Password = "dir123",
                FullName = "Директор",
                Role = UserRole.OrganizationHead,
                DepartmentId = 0
            },

            // 4. Начальник отдела (Отдел разработки, DepartmentId = 1)
            new User {
                Id = 4,
                Login = "head_dev",
                Password = "head123",
                FullName = "Руководитель отдела_1",
                Role = UserRole.DepartmentHead,
                DepartmentId = 1
            },

            // 5. Сотрудник отдела (Отдел разработки, DepartmentId = 1)
            new User {
                Id = 5,
                Login = "emp1",
                Password = "emp123",
                FullName = "Сотрудник_1_1",
                Role = UserRole.Employee,
                DepartmentId = 1
            },

            // 6. Ещё один сотрудник того же отдела (для тестов начальника)
            new User {
                Id = 6,
                Login = "emp2",
                Password = "emp123",
                FullName = "Сотрудник_1_2",
                Role = UserRole.Employee,
                DepartmentId = 1
            },

            // 7. Сотрудник другого отдела (Отдел продаж, DepartmentId = 2)
            new User {
                Id = 7,
                Login = "emp3",
                Password = "emp123",
                FullName = "Сотрудник_2_1",
                Role = UserRole.Employee,
                DepartmentId = 2
            }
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
        // --- Новые методы для админки ---

        public List<Department> GetDepartments()
        {
            // Берём отделы из DictionaryService (единый источник данных)
            var dictService = new DictionaryService();
            var departments = dictService.LoadDepartments();

            // Добавляем пункт для админов/руководителей
            departments.Insert(0, new Department { Id = 0, Name = "— Без отдела —" });

            return departments;
        }

        public void AddUser(User user)
        {
            var users = LoadUsers();
            user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);
            SaveUsers(users);
        }

        public void UpdateUser(User updatedUser)
        {
            var users = LoadUsers();
            var existingUser = users.FirstOrDefault(u => u.Id == updatedUser.Id);
            if (existingUser != null)
            {
                existingUser.Login = updatedUser.Login;
                existingUser.Password = updatedUser.Password;
                existingUser.FullName = updatedUser.FullName;
                existingUser.Role = updatedUser.Role;
                existingUser.DepartmentId = updatedUser.DepartmentId;
                existingUser.IsActive = updatedUser.IsActive;
                SaveUsers(users);
            }
        }

        public void DeleteUser(int userId)
        {
            var users = LoadUsers();
            var userToRemove = users.FirstOrDefault(u => u.Id == userId);
            if (userToRemove != null)
            {
                users.Remove(userToRemove);
                SaveUsers(users);
            }
        }
    }
}