using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Work_time_system.Models;

namespace Work_time_system.Services
{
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

        public void AddRequest(Request request)
        {
            var requests = LoadRequests();
            request.Id = requests.Count > 0 ? requests.Max(r => r.Id) + 1 : 1;
            request.Status = RequestStatus.Pending;
            requests.Add(request);
            SaveRequests(requests);
        }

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

        public List<Request> GetMyRequests(int userId)
        {
            return LoadRequests().Where(r => r.UserId == userId).OrderByDescending(r => r.StartDate).ToList();
        }

        public List<Request> GetDepartmentRequests(int departmentId)
        {
            return LoadRequests().Where(r => r.DepartmentId == departmentId).OrderByDescending(r => r.StartDate).ToList();
        }

        public List<Request> GetAllRequests()
        {
            return LoadRequests().OrderByDescending(r => r.StartDate).ToList();
        }
    }
}