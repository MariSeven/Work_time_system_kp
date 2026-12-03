namespace Work_time_system.Models
{
    public enum UserRole
    {
        Employee,           // Сотрудник отдела
        DepartmentHead,     // Начальник отдела
        HR,                 // HR-специалист
        OrganizationHead,   // Руководитель организации
        Admin               // Системный администратор
    }

    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
        public int DepartmentId { get; set; }

        // Добавь это свойство в класс User
        public bool IsActive { get; set; } = true; // true - активен, false - заблокирован

        public string StatusText => IsActive ? "Активен" : "Заблокирован";
    }

}