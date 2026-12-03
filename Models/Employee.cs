namespace Work_time_system.Models
{
    /// <summary>
    /// Статусы присутствия сотрудника на рабочем месте.
    /// </summary>
    public enum EmployeeStatus
    {
        AtWork,
        OnBreak,
        OnVacation,
        OnSickLeave,
        Absent
    }

    /// <summary>
    /// Карточка сотрудника организации.
    /// </summary>
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public int DepartmentId { get; set; }
        public EmployeeStatus Status { get; set; }

        /// <summary>
        /// Текстовое представление текущего статуса сотрудника.
        /// </summary>
        public string StatusText => Status switch
        {
            EmployeeStatus.AtWork => "На работе",
            EmployeeStatus.OnBreak => "На перерыве",
            EmployeeStatus.OnVacation => "В отпуске",
            EmployeeStatus.OnSickLeave => "На больничном",
            EmployeeStatus.Absent => "Отсутствует",
            _ => "Неизвестно"
        };
    }
}