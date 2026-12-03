using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Work_time_system.Models;

namespace Work_time_system.Services
{
    /// <summary>
    /// Сервис управления учётными записями пользователей.
    /// Выполняет загрузку, сохранение, добавление, редактирование и удаление пользователей.
    /// Данные хранятся в файле users.json.
    /// </summary>
    public class UserService
    {
        private readonly string _filePath = "users.json";

        /// <summary>
        /// Загружает список пользователей из файла.
        /// Если файл отсутствует, создаёт набор тестовых пользователей.
        /// </summary>
        public List<User> LoadUsers()
        {
            if (!File.Exists(_filePath))
            {
                var defaultUsers = new List<User>
                {
                    new User { Id = 1, Login = "admin", Password = "admin123",
                        FullName = "Администратор Системы", Role = UserRole.Admin, DepartmentId = 0 },
                    new User { Id = 2, Login = "hr", Password = "hr123",
                        FullName = "Иванова Мария Сергеевна", Role = UserRole.HR, DepartmentId = 0 },
                    new User { Id = 3, Login = "director", Password = "dir123",
                        FullName = "Смирнов Алексей Петрович", Role = UserRole.OrganizationHead, DepartmentId = 0 },
                    new User { Id = 4, Login = "head_dev", Password = "head123",
                        FullName = "Кузнецов Дмитрий Игоревич", Role = UserRole.DepartmentHead, DepartmentId = 1 },
                    new User { Id = 5, Login = "emp1", Password = "emp123",
                        FullName = "Петров Павел Павлович", Role = UserRole.Employee, DepartmentId = 1 },
                    new User { Id = 6, Login = "emp2", Password = "emp123",
                        FullName = "Сидорова Анна Владимировна", Role = UserRole.Employee, DepartmentId = 1 },
                    new User { Id = 7, Login = "emp3", Password = "emp123",
                        FullName = "Орлов Николай Андреевич", Role = UserRole.Employee, DepartmentId = 2 }
                };
                SaveUsers(defaultUsers);
                return defaultUsers;
            }

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<User>>(json);
        }

        /// <summary>
        /// Сохраняет список пользователей в файл.
        /// </summary>
        public void SaveUsers(List<User> users)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(users, options);
            File.WriteAllText(_filePath, json);
        }

        /// <summary>
        /// Возвращает список отделов из справочника.
        /// </summary>
        public List<Department> GetDepartments()
        {
            var dictService = new DictionaryService();
            var departments = dictService.LoadDepartments();
            departments.Insert(0, new Department { Id = 0, Name = "Без отдела" });
            return departments;
        }

        /// <summary>
        /// Добавляет нового пользователя в систему.
        /// </summary>
        public void AddUser(User user)
        {
            var users = LoadUsers();
            user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);
            SaveUsers(users);
        }

        /// <summary>
        /// Обновляет данные существующего пользователя.
        /// </summary>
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

        /// <summary>
        /// Удаляет пользователя из системы.
        /// </summary>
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