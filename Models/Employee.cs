namespace Work_time_system.Models
{
    public enum EmployeeStatus
    {
        AtWork,         // На работе
        OnBreak,        // На перерыве
        OnVacation,     // В отпуске
        OnSickLeave,    // На больничном
        Absent          // Отсутствует
    }

    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public int DepartmentId { get; set; }
        public EmployeeStatus Status { get; set; }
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