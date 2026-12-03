using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Work_time_system.Models;

namespace Work_time_system.Services
{
    /// <summary>
    /// Сервис управления заявками сотрудников.
    /// Выполняет создание, сохранение и изменение статусов заявок.
    /// Данные хранятся в файле requests.json.
    /// </summary>
    public class RequestService
    {
        private readonly string _filePath = "requests.json";

        public List<Request> LoadRequests()
        {
            if (!File.Exists(_filePath)) return new List<Request>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Request>>(json);
        }

        public void SaveRequests(List<Request> requests)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(requests, options));
        }

        /// <summary>
        /// Создаёт новую заявку со статусом "На рассмотрении".
        /// </summary>
        public void AddRequest(Request request)
        {
            var requests = LoadRequests();
            request.Id = requests.Count > 0 ? requests.Max(r => r.Id) + 1 : 1;
            request.Status = RequestStatus.Pending;
            requests.Add(request);
            SaveRequests(requests);
        }

        /// <summary>
        /// Изменяет статус существующей заявки.
        /// </summary>
        public void UpdateStatus(int requestId, RequestStatus newStatus)
        {
            var requests = LoadRequests();
            var request = requests.FirstOrDefault(r => r.Id == requestId);
            if (request != null)
            {
                request.Status = newStatus;
                SaveRequests(requests);
            }
        }

        /// <summary>
        /// Возвращает заявки указанного пользователя.
        /// </summary>
        public List<Request> GetMyRequests(int userId)
        {
            return LoadRequests().Where(r => r.UserId == userId).OrderByDescending(r => r.StartDate).ToList();
        }

        /// <summary>
        /// Возвращает заявки сотрудников указанного отдела.
        /// </summary>
        public List<Request> GetDepartmentRequests(int departmentId)
        {
            return LoadRequests().Where(r => r.DepartmentId == departmentId).OrderByDescending(r => r.StartDate).ToList();
        }

        /// <summary>
        /// Возвращает все заявки системы.
        /// </summary>
        public List<Request> GetAllRequests()
        {
            return LoadRequests().OrderByDescending(r => r.StartDate).ToList();
        }
    }
}