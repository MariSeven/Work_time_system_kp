using System;

namespace Work_time_system.Models
{
    /// <summary>
    /// Типы заявок на отсутствие.
    /// </summary>
    public enum RequestType
    {
        Vacation,
        SickLeave,
        DayOff
    }

    /// <summary>
    /// Статусы рассмотрения заявок.
    /// </summary>
    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    /// <summary>
    /// Заявка сотрудника на отпуск, больничный или отгул.
    /// </summary>
    public class Request
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; }
        public int DepartmentId { get; set; }
        public RequestType Type { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Comment { get; set; }
        public RequestStatus Status { get; set; }

        public string TypeText => Type switch
        {
            RequestType.Vacation => "Отпуск",
            RequestType.SickLeave => "Больничный",
            RequestType.DayOff => "Отгул",
            _ => "Неизвестно"
        };

        public string StatusText => Status switch
        {
            RequestStatus.Pending => "На рассмотрении",
            RequestStatus.Approved => "Одобрена",
            RequestStatus.Rejected => "Отклонена",
            _ => "Неизвестно"
        };
    }
}