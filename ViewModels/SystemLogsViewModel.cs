using System.Collections.ObjectModel;
using System.Linq;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.ViewModels
{
    public class SystemLogsViewModel : ViewModelBase
    {
        private readonly LogService _service;
        public ObservableCollection<SystemLog> Logs { get; }

        public SystemLogsViewModel()
        {
            _service = new LogService();
            Logs = new ObservableCollection<SystemLog>();
            LoadData();
        }

        private void LoadData()
        {
            Logs.Clear();
            // Показываем последние 100 записей, от новых к старым
            var logs = _service.LoadLogs().OrderByDescending(l => l.Timestamp).Take(100);
            foreach (var log in logs) Logs.Add(log);
        }
    }
}