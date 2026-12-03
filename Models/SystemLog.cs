using System;

namespace Work_time_system.Models
{
    /// <summary>
    /// Запись журнала аудита системы.
    /// Фиксирует действия пользователей (входы, изменения настроек).
    /// </summary>
    public class SystemLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserLogin { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
    }
}