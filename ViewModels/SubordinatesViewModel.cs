using System.Collections.ObjectModel;
using System.Linq;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.ViewModels
{
    public class SubordinatesViewModel : ViewModelBase
    {
        private readonly EmployeeService _service;
        private string _searchText;
        private ObservableCollection<Employee> _allEmployees;
        private ObservableCollection<Employee> _filteredEmployees;

        public ObservableCollection<Employee> FilteredEmployees
        {
            get => _filteredEmployees;
            set { _filteredEmployees = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterEmployees();
            }
        }

        public SubordinatesViewModel()
        {
            _service = new EmployeeService();
            _allEmployees = new ObservableCollection<Employee>();
            _filteredEmployees = new ObservableCollection<Employee>();

            LoadData();
        }

        private void LoadData()
        {
            if (UserSession.CurrentUser == null) return;
            var currentUser = UserSession.CurrentUser;
            var employees = _service.GetEmployeesByDepartment(currentUser.DepartmentId);

            _allEmployees.Clear();
            foreach (var emp in employees)
            {
                _allEmployees.Add(emp);
            }

            FilterEmployees();
        }

        private void FilterEmployees()
        {
            FilteredEmployees.Clear();

            var filtered = string.IsNullOrEmpty(SearchText)
                ? _allEmployees
                : _allEmployees.Where(e => e.FullName.ToLower().Contains(SearchText.ToLower()) ||
                                           e.Position.ToLower().Contains(SearchText.ToLower()));

            foreach (var emp in filtered)
            {
                FilteredEmployees.Add(emp);
            }
        }
    }
}