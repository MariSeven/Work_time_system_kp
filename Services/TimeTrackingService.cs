using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Work_time_system.Models;

namespace Work_time_system.Services
{
    /// <summary>
    /// Сервис учёта рабочего времени.
    /// Выполняет регистрацию начала/окончания работы и перерывов,
    /// расчёт отработанных часов, хранение записей в файле time_records.json.
    /// </summary>
    public class TimeTrackingService
    {
        private readonly string _filePath = "time_records.json";

        public List<TimeRecord> LoadRecords()
        {
            if (!File.Exists(_filePath))
                return new List<TimeRecord>();

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<TimeRecord>>(json);
        }

        public void SaveRecords(List<TimeRecord> records)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(records, options);
            File.WriteAllText(_filePath, json);
        }

        /// <summary>
        /// Регистрирует начало рабочего дня.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Если уже существует активная сессия на текущий день.
        /// </exception>
        public TimeRecord StartWork(int userId)
        {
            var records = LoadRecords();

            var activeSession = records.FirstOrDefault(r =>
                r.UserId == userId && r.Date.Date == DateTime.Today.Date && r.Status != "Завершено");

            if (activeSession != null)
                throw new InvalidOperationException("У вас уже есть активная сессия. Завершите её перед началом новой.");

            var newRecord = new TimeRecord
            {
                Id = records.Count > 0 ? records.Max(r => r.Id) + 1 : 1,
                UserId = userId,
                Date = DateTime.Now,
                StartTime = DateTime.Now,
                Status = "Работа"
            };

            records.Add(newRecord);
            SaveRecords(records);

            return newRecord;
        }

        /// <summary>
        /// Регистрирует окончание рабочего дня и рассчитывает отработанные часы.
        /// </summary>
        public TimeRecord EndWork(int userId)
        {
            var records = LoadRecords();

            var activeSession = records.FirstOrDefault(r =>
                r.UserId == userId && r.Date.Date == DateTime.Today.Date && r.Status != "Завершено");

            if (activeSession == null)
                throw new InvalidOperationException("У вас нет активной сессии.");

            activeSession.EndTime = DateTime.Now;
            activeSession.Status = "Завершено";

            var workDuration = activeSession.EndTime.Value - activeSession.StartTime.Value;
            var breakDuration = TimeSpan.Zero;

            if (activeSession.BreakStart.HasValue && activeSession.BreakEnd.HasValue)
                breakDuration = activeSession.BreakEnd.Value - activeSession.BreakStart.Value;

            activeSession.HoursWorked = (workDuration - breakDuration).TotalHours;

            SaveRecords(records);
            return activeSession;
        }

        /// <summary>
        /// Регистрирует начало обеденного перерыва.
        /// </summary>
        public TimeRecord StartBreak(int userId)
        {
            var records = LoadRecords();

            var activeSession = records.FirstOrDefault(r =>
                r.UserId == userId && r.Date.Date == DateTime.Today.Date && r.Status == "Работа");

            if (activeSession == null)
                throw new InvalidOperationException("Сначала начните работу.");

            activeSession.BreakStart = DateTime.Now;
            activeSession.Status = "Перерыв";

            SaveRecords(records);
            return activeSession;
        }

        /// <summary>
        /// Регистрирует окончание обеденного перерыва.
        /// </summary>
        public TimeRecord EndBreak(int userId)
        {
            var records = LoadRecords();

            var activeSession = records.FirstOrDefault(r =>
                r.UserId == userId && r.Date.Date == DateTime.Today.Date && r.Status == "Перерыв");

            if (activeSession == null)
                throw new InvalidOperationException("У вас нет активного перерыва.");

            activeSession.BreakEnd = DateTime.Now;
            activeSession.Status = "Работа";

            SaveRecords(records);
            return activeSession;
        }

        /// <summary>
        /// Возвращает все записи учёта времени указанного пользователя,
        /// отсортированные по убыванию даты.
        /// </summary>
        public List<TimeRecord> GetRecordsByUser(int userId)
        {
            var records = LoadRecords();
            return records.Where(r => r.UserId == userId).OrderByDescending(r => r.Date).ToList();
        }
    }
}