using System;

namespace Work_time_system.Models
{
    /// <summary>
    /// Запись учёта рабочего времени сотрудника.
    /// Хранит время начала/окончания работы и перерыва.
    /// </summary>
    public class TimeRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime? BreakStart { get; set; }
        public DateTime? BreakEnd { get; set; }
        public double HoursWorked { get; set; }
        public string Status { get; set; }
    }
}