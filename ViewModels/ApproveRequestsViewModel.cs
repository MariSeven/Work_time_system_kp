using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.ViewModels
{
    /// <summary>
    /// ViewModel страницы согласования заявок.
    /// Начальник отдела видит заявки своих подчинённых,
    /// HR и руководитель организации — заявки всей организации.
    /// Отображаются только заявки со статусом "На рассмотрении".
    /// </summary>
    public class ApproveRequestsViewModel : ViewModelBase
    {
        private readonly RequestService _service;

        public ObservableCollection<Request> Requests { get; }
        public ICommand ApproveCommand { get; }
        public ICommand RejectCommand { get; }

        public ApproveRequestsViewModel()
        {
            _service = new RequestService();
            Requests = new ObservableCollection<Request>();
            ApproveCommand = new RelayCommand(Approve);
            RejectCommand = new RelayCommand(Reject);
            LoadData();
        }

        private void LoadData()
        {
            if (UserSession.CurrentUser == null) return;

            Requests.Clear();
            var currentUser = UserSession.CurrentUser;

            var list = currentUser.Role == UserRole.HR || currentUser.Role == UserRole.OrganizationHead
                ? _service.GetAllRequests()
                : _service.GetDepartmentRequests(currentUser.DepartmentId);

            foreach (var req in list)
            {
                if (req.Status == RequestStatus.Pending)
                    Requests.Add(req);
            }
        }

        /// <summary>
        /// Одобрляет выбранную заявку.
        /// </summary>
        private void Approve(object parameter)
        {
            if (parameter is Request req)
            {
                _service.UpdateStatus(req.Id, RequestStatus.Approved);
                LoadData();
                MessageBox.Show($"Заявка от {req.EmployeeName} одобрена.",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Отклоняет выбранную заявку.
        /// </summary>
        private void Reject(object parameter)
        {
            if (parameter is Request req)
            {
                _service.UpdateStatus(req.Id, RequestStatus.Rejected);
                LoadData();
                MessageBox.Show($"Заявка от {req.EmployeeName} отклонена.",
                    "Отклонено", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}