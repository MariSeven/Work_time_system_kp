using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.ViewModels
{
    /// <summary>
    /// ViewModel страницы "Мои заявки".
    /// Позволяет сотруднику подать заявку на отпуск, больничный или отгул
    /// и просматривать историю своих заявок со статусами.
    /// </summary>
    public class MyRequestsViewModel : ViewModelBase
    {
        private readonly RequestService _service;
        private RequestType _selectedType;
        private DateTime _startDate = DateTime.Today;
        private DateTime _endDate = DateTime.Today;
        private string _comment;

        private bool _isVacation = true;
        private bool _isSickLeave;
        private bool _isDayOff;

        public ObservableCollection<Request> MyRequests { get; }
        public ICommand SubmitCommand { get; }

        public RequestType SelectedType
        {
            get => _selectedType;
            set { _selectedType = value; OnPropertyChanged(); }
        }

        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }

        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); }
        }

        public bool IsVacation
        {
            get => _isVacation;
            set { _isVacation = value; OnPropertyChanged(); if (value) SelectedType = RequestType.Vacation; }
        }

        public bool IsSickLeave
        {
            get => _isSickLeave;
            set { _isSickLeave = value; OnPropertyChanged(); if (value) SelectedType = RequestType.SickLeave; }
        }

        public bool IsDayOff
        {
            get => _isDayOff;
            set { _isDayOff = value; OnPropertyChanged(); if (value) SelectedType = RequestType.DayOff; }
        }

        public MyRequestsViewModel()
        {
            _service = new RequestService();
            MyRequests = new ObservableCollection<Request>();
            SubmitCommand = new RelayCommand(SubmitRequest);
            LoadData();
        }

        private void LoadData()
        {
            if (UserSession.CurrentUser == null) return;

            MyRequests.Clear();
            foreach (var req in _service.GetMyRequests(UserSession.CurrentUser.Id))
                MyRequests.Add(req);
        }

        /// <summary>
        /// Создаёт и отправляет новую заявку.
        /// Выполняет проверку корректности диапазона дат.
        /// </summary>
        private void SubmitRequest(object parameter)
        {
            if (EndDate < StartDate)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newReq = new Request
            {
                UserId = UserSession.CurrentUser.Id,
                EmployeeName = UserSession.CurrentUser.FullName,
                DepartmentId = UserSession.CurrentUser.DepartmentId,
                Type = SelectedType,
                StartDate = StartDate,
                EndDate = EndDate,
                Comment = Comment
            };

            _service.AddRequest(newReq);
            Comment = string.Empty;
            LoadData();
            MessageBox.Show("Заявка успешно отправлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}