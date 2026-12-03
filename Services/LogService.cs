using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Work_time_system.Models;

namespace Work_time_system.Services
{
    /// <summary>
    /// Сервис ведения журнала аудита системы.
    /// Записывает действия пользователей в файл system_logs.json.
    /// </summary>
    public class LogService
    {
        private readonly string _filePath = "system_logs.json";

        /// <summary>
        /// Добавляет новую запись в журнал аудита.
        /// </summary>
        public void AddLog(SystemLog log)
        {
            var logs = LoadLogs();
            log.Id = logs.Count > 0 ? logs.Max(l => l.Id) + 1 : 1;
            log.Timestamp = DateTime.Now;
            logs.Add(log);
            SaveLogs(logs);
        }

        public List<SystemLog> LoadLogs()
        {
            if (!File.Exists(_filePath)) return new List<SystemLog>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<SystemLog>>(json);
        }

        private void SaveLogs(List<SystemLog> logs)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(logs, options));
        }
    }
}