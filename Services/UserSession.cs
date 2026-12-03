using Work_time_system.Models;

namespace Work_time_system.Services
{
    public static class UserSession
    {
        // Здесь будет храниться пользователь, который успешно вошел
        public static User CurrentUser { get; set; }
    }
}