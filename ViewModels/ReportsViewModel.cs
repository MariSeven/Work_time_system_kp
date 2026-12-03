using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using Work_time_system.Commands;
using Work_time_system.Services;

namespace Work_time_system.ViewModels
{
    /// <summary>
    /// ViewModel страницы формирования отчётов.
    /// Предоставляет команды генерации файлов Excel:
    /// табель учёта рабочего времени, отчёт по переработкам, график отпусков.
    /// </summary>
    public class ReportsViewModel : ViewModelBase
    {
        private readonly ReportService _reportService;
        private readonly TimeTrackingService _timeService;
        private readonly UserService _userService;
        private readonly RequestService _requestService;

        public ICommand GenerateTimesheetCommand { get; }
        public ICommand GenerateOvertimeCommand { get; }
        public ICommand GenerateVacationCommand { get; }

        public ReportsViewModel()
        {
            _reportService = new ReportService();
            _timeService = new TimeTrackingService();
            _userService = new UserService();
            _requestService = new RequestService();

            GenerateTimesheetCommand = new RelayCommand(GenerateTimesheet);
            GenerateOvertimeCommand = new RelayCommand(GenerateOvertime);
            GenerateVacationCommand = new RelayCommand(GenerateVacation);
        }

        /// <summary>
        /// Формирует и сохраняет файл табеля учёта рабочего времени.
        /// </summary>
        private void GenerateTimesheet(object parameter)
        {
            var records = _timeService.LoadRecords();
            var users = _userService.LoadUsers();

            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = "Табель_учёта_рабочего_времени.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                _reportService.GenerateTimesheetReport(records, users, dialog.FileName);
                MessageBox.Show("Табель успешно сформирован!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Формирует и сохраняет файл отчёта по переработкам.
        /// </summary>
        private void GenerateOvertime(object parameter)
        {
            var records = _timeService.LoadRecords();
            var users = _userService.LoadUsers();

            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = "Отчёт_по_переработкам.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                _reportService.GenerateOvertimeReport(records, users, dialog.FileName);
                MessageBox.Show("Отчёт по переработкам сформирован!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Формирует и сохраняет файл графика отпусков.
        /// </summary>
        private void GenerateVacation(object parameter)
        {
            var requests = _requestService.LoadRequests();
            var users = _userService.LoadUsers();

            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = "График_отпусков.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                _reportService.GenerateVacationSchedule(requests, users, dialog.FileName);
                MessageBox.Show("График отпусков сформирован!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}