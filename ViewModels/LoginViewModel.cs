using System.Linq;
using System.Windows;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly UserService _userService;
        private string _login;
        private string _password;
        private string _errorMessage;
        private bool _isErrorVisible;

        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); HideError(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); HideError(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public bool IsErrorVisible
        {
            get => _isErrorVisible;
            set { _isErrorVisible = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _userService = new UserService();
            LoginCommand = new RelayCommand(ExecuteLogin);
            IsErrorVisible = false;
        }

        private void HideError()
        {
            if (IsErrorVisible)
            {
                IsErrorVisible = false;
                ErrorMessage = string.Empty;
            }
        }

        private void ExecuteLogin(object parameter)
        {
            var users = _userService.LoadUsers();
            var user = users.FirstOrDefault(u => u.Login == Login && u.Password == Password);

            if (user != null)
            {
                MessageBox.Show($"Добро пожаловать, {user.FullName}!\nРоль: {user.Role}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                ErrorMessage = "Неверный логин или пароль";
                IsErrorVisible = true;  // ← Это должно сработать
                Login = string.Empty;
                Password = string.Empty;
            }
        }
    }
}