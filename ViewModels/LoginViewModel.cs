using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Services;
using Work_time_system.Views;

namespace Work_time_system.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly UserService _userService;
        private string _login;
        private string _password;
        private string _errorMessage;
        private bool _isErrorVisible;
        private bool _suppressHideError;  // ← НОВЫЙ ФЛАГ

        public event Action ClearPasswordRequested;

        public string Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged();
                HideError();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                HideError();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public bool IsErrorVisible
        {
            get => _isErrorVisible;
            set
            {
                _isErrorVisible = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _userService = new UserService();
            LoginCommand = new RelayCommand(ExecuteLogin);
            IsErrorVisible = false;
            ErrorMessage = string.Empty;
        }

        private void HideError()
        {
            // Если флаг установлен — не скрываем ошибку
            if (_suppressHideError) return;

            if (IsErrorVisible)
            {
                IsErrorVisible = false;
                ErrorMessage = string.Empty;
            }
        }

        private void ExecuteLogin(object parameter)
        {
            var users = _userService.LoadUsers();
            var user = users.FirstOrDefault(u => u.Login == Login && u.Password == Password && u.IsActive);

            if (user != null)
            {
                // Сохраняем пользователя в сессию
                Services.UserSession.CurrentUser = user;

                // Открываем главное окно
                var mainWindow = new Views.MainWindow();
                mainWindow.Show();

                // Закрываем окно авторизации (находим его через Application.Current.Windows)
                var loginWindow = System.Windows.Application.Current.Windows
                    .Cast<Window>()
                    .FirstOrDefault(w => w is LoginView);
                loginWindow?.Close();
                // Внутри if (user != null), перед открытием главного окна:
                var logService = new Services.LogService();
                logService.AddLog(new Models.SystemLog
                {
                    UserLogin = user.Login,
                    Action = "Вход в систему",
                    Details = $"Успешная авторизация. Роль: {user.Role}"
                });
            }
            else
            {
                _suppressHideError = true;
                ErrorMessage = "Неверный логин или пароль";
                IsErrorVisible = true;
                Login = string.Empty;

                ClearPasswordRequested?.Invoke();
                _suppressHideError = false;
            }
        }
    }
}