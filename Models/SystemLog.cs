using System;

namespace Work_time_system.Models
{
    /// <summary>
    /// Модель записи системного лога (журнал аудита).
    /// </summary>
    public class SystemLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserLogin { get; set; }
        public string Action { get; set; } // Например: "Вход в систему", "Удаление пользователя"
        public string Details { get; set; }
    }
}