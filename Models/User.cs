using System;

namespace Work_time_system.Models
{
    /// <summary>
    /// Роли пользователей системы.
    /// </summary>
    public enum UserRole
    {
        Employee,
        DepartmentHead,
        HR,
        OrganizationHead,
        Admin
    }

    /// <summary>
    /// Учётная запись пользователя системы.
    /// Хранит данные для авторизации и разграничения прав доступа.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
        public int DepartmentId { get; set; }
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Текстовое представление статуса учётной записи.
        /// </summary>
        public string StatusText => IsActive ? "Активен" : "Заблокирован";
    }
}