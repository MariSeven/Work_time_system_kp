using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Services;
using Work_time_system.Views;

namespace Work_time_system.ViewModels
{
    /// <summary>
    /// ViewModel страницы управления пользователями (для администратора).
    /// Позволяет добавлять, редактировать и удалять учётные записи.
    /// </summary>
    public class UsersManagementViewModel : ViewModelBase
    {
        private readonly UserService _service;
        private User _selectedUser;

        public ObservableCollection<User> Users { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public User SelectedUser
        {
            get => _selectedUser;
            set { _selectedUser = value; OnPropertyChanged(); }
        }

        public UsersManagementViewModel()
        {
            _service = new UserService();
            Users = new ObservableCollection<User>();

            AddCommand = new RelayCommand(AddUser);
            EditCommand = new RelayCommand(EditUser, o => SelectedUser != null);
            DeleteCommand = new RelayCommand(DeleteUser, o => SelectedUser != null);

            LoadData();
        }

        private void LoadData()
        {
            Users.Clear();
            foreach (var user in _service.LoadUsers())
                Users.Add(user);
        }

        private void AddUser(object parameter)
        {
            var window = new AddEditUserWindow();
            window.Owner = Application.Current.MainWindow;
            if (window.ShowDialog() == true)
                LoadData();
        }

        private void EditUser(object parameter)
        {
            if (SelectedUser == null) return;

            var window = new AddEditUserWindow(SelectedUser);
            window.Owner = Application.Current.MainWindow;
            if (window.ShowDialog() == true)
                LoadData();
        }

        /// <summary>
        /// Удаляет выбранного пользователя после подтверждения действия.
        /// </summary>
        private void DeleteUser(object parameter)
        {
            if (SelectedUser == null) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить пользователя {SelectedUser.FullName}?",
                "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _service.DeleteUser(SelectedUser.Id);
                LoadData();
            }
        }
    }
}