using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.ViewModels
{
    /// <summary>
    /// ViewModel страницы справочников (для администратора).
    /// Позволяет добавлять и удалять отделы организации.
    /// </summary>
    public class DictionariesViewModel : ViewModelBase
    {
        private readonly DictionaryService _service;
        private string _newDeptName;
        private Department _selectedDept;

        public ObservableCollection<Department> Departments { get; }
        public ICommand AddDeptCommand { get; }
        public ICommand DeleteDeptCommand { get; }

        public string NewDeptName
        {
            get => _newDeptName;
            set { _newDeptName = value; OnPropertyChanged(); }
        }

        public Department SelectedDept
        {
            get => _selectedDept;
            set { _selectedDept = value; OnPropertyChanged(); }
        }

        public DictionariesViewModel()
        {
            _service = new DictionaryService();
            Departments = new ObservableCollection<Department>();
            AddDeptCommand = new RelayCommand(AddDept);
            DeleteDeptCommand = new RelayCommand(DeleteDept, o => SelectedDept != null);
            LoadData();
        }

        private void LoadData()
        {
            Departments.Clear();
            foreach (var d in _service.LoadDepartments())
                Departments.Add(d);
        }

        /// <summary>
        /// Добавляет новый отдел в справочник.
        /// </summary>
        private void AddDept(object p)
        {
            if (string.IsNullOrWhiteSpace(NewDeptName)) return;
            _service.AddDepartment(NewDeptName);
            NewDeptName = string.Empty;
            LoadData();
        }

        /// <summary>
        /// Удаляет выбранный отдел из справочника.
        /// </summary>
        private void DeleteDept(object p)
        {
            if (SelectedDept == null) return;

            var res = MessageBox.Show(
                $"Удалить отдел '{SelectedDept.Name}'?",
                "Подтверждение", MessageBoxButton.YesNo);

            if (res == MessageBoxResult.Yes)
            {
                _service.DeleteDepartment(SelectedDept.Id);
                LoadData();
            }
        }
    }
}