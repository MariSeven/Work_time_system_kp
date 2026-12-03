using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.ViewModels
{
    /// <summary>
    /// ViewModel страницы отметок времени.
    /// Управляет кнопками начала/окончания работы и перерывов,
    /// отображает таблицу записей и текущий статус рабочего дня.
    /// </summary>
    public class TimeTrackingViewModel : ViewModelBase
    {
        private readonly TimeTrackingService _service;
        private TimeRecord _currentSession;
        private string _statusMessage;

        private bool _canStartWork;
        private bool _canEndWork;
        private bool _canStartBreak;
        private bool _canEndBreak;

        public ObservableCollection<TimeRecord> Records { get; }

        public TimeRecord CurrentSession
        {
            get => _currentSession;
            set { _currentSession = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public bool CanStartWork
        {
            get => _canStartWork;
            set { _canStartWork = value; OnPropertyChanged(); }
        }

        public bool CanEndWork
        {
            get => _canEndWork;
            set { _canEndWork = value; OnPropertyChanged(); }
        }

        public bool CanStartBreak
        {
            get => _canStartBreak;
            set { _canStartBreak = value; OnPropertyChanged(); }
        }

        public bool CanEndBreak
        {
            get => _canEndBreak;
            set { _canEndBreak = value; OnPropertyChanged(); }
        }

        public ICommand StartWorkCommand { get; }
        public ICommand EndWorkCommand { get; }
        public ICommand StartBreakCommand { get; }
        public ICommand EndBreakCommand { get; }

        public TimeTrackingViewModel()
        {
            _service = new TimeTrackingService();
            Records = new ObservableCollection<TimeRecord>();

            StartWorkCommand = new RelayCommand(StartWork);
            EndWorkCommand = new RelayCommand(EndWork);
            StartBreakCommand = new RelayCommand(StartBreak);
            EndBreakCommand = new RelayCommand(EndBreak);

            LoadData();
        }

        /// <summary>
        /// Загружает записи учёта времени текущего пользователя
        /// и обновляет состояние кнопок в зависимости от активной сессии.
        /// </summary>
        private void LoadData()
        {
            if (UserSession.CurrentUser == null) return;

            var userId = UserSession.CurrentUser.Id;
            var records = _service.GetRecordsByUser(userId);

            Records.Clear();
            foreach (var record in records)
                Records.Add(record);

            CurrentSession = records.FirstOrDefault(r =>
                r.Date.Date == DateTime.Today.Date && r.Status != "Завершено");

            UpdateButtons();
        }

        /// <summary>
        /// Обновляет доступность кнопок и текст статуса
        /// в зависимости от текущего состояния рабочей сессии.
        /// </summary>
        private void UpdateButtons()
        {
            if (CurrentSession == null)
            {
                CanStartWork = true;
                CanEndWork = false;
                CanStartBreak = false;
                CanEndBreak = false;
                StatusMessage = "Рабочий день не начат";
            }
            else if (CurrentSession.Status == "Работа")
            {
                CanStartWork = false;
                CanEndWork = true;
                CanStartBreak = true;
                CanEndBreak = false;
                StatusMessage = $"Работа начата в {CurrentSession.StartTime:HH:mm}";
            }
            else if (CurrentSession.Status == "Перерыв")
            {
                CanStartWork = false;
                CanEndWork = true;
                CanStartBreak = false;
                CanEndBreak = true;
                StatusMessage = $"Перерыв с {CurrentSession.BreakStart:HH:mm}";
            }
        }

        private void StartWork(object parameter)
        {
            try
            {
                _service.StartWork(UserSession.CurrentUser.Id);
                LoadData();
                MessageBox.Show("Рабочий день начат!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EndWork(object parameter)
        {
            try
            {
                var record = _service.EndWork(UserSession.CurrentUser.Id);
                LoadData();
                MessageBox.Show($"Рабочий день завершён!\nОтработано часов: {record.HoursWorked:F2}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StartBreak(object parameter)
        {
            try
            {
                _service.StartBreak(UserSession.CurrentUser.Id);
                LoadData();
                MessageBox.Show("Перерыв начат!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EndBreak(object parameter)
        {
            try
            {
                _service.EndBreak(UserSession.CurrentUser.Id);
                LoadData();
                MessageBox.Show("Перерыв завершён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}