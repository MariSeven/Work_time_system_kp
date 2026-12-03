using Work_time_system.Models;

namespace Work_time_system.Services
{
    /// <summary>
    /// Глобальная сессия текущего пользователя.
    /// Хранит данные авторизованного пользователя на время работы приложения.
    /// </summary>
    public static class UserSession
    {
        public static User CurrentUser { get; set; }
    }
}