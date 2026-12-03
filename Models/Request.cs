using System;

namespace Work_time_system.Models
{
    public enum RequestType
    {
        Vacation,   // Отпуск
        SickLeave,  // Больничный
        DayOff      // Отгул
    }

    public enum RequestStatus
    {
        Pending,    // На рассмотрении
        Approved,   // Одобрена
        Rejected    // Отклонена
    }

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