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
    /// <summary>
    /// ViewModel окна авторизации.
    /// Выполняет проверку учётных данных, управление отображением ошибки
    /// и переход в главный интерфейс при успешном входе.
    /// </summary>
    public class LoginViewModel : ViewModelBase
    {
        private readonly UserService _userService;
        private string _login;
        private string _password;
        private string _errorMessage;
        private bool _isErrorVisible;
        private bool _suppressHideError;

        /// <summary>
        /// Событие запроса очистки поля пароля (PasswordBox не поддерживает Binding).
        /// </summary>
        public event Action ClearPasswordRequested;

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
            ErrorMessage = string.Empty;
        }

        /// <summary>
        /// Скрывает сообщение об ошибке, если оно отображается.
        /// Не выполняется, если установлен флаг подавления (при программной очистке полей).
        /// </summary>
        private void HideError()
        {
            if (_suppressHideError) return;

            if (IsErrorVisible)
            {
                IsErrorVisible = false;
                ErrorMessage = string.Empty;
            }
        }

        /// <summary>
        /// Выполняет проверку учётных данных и вход в систему.
        /// При успехе — создаёт сессию пользователя, записывает лог и открывает главное окно.
        /// При неудаче — отображает сообщение об ошибке и очищает поля ввода.
        /// </summary>
        private void ExecuteLogin(object parameter)
        {
            var users = _userService.LoadUsers();
            var user = users.FirstOrDefault(u =>
                u.Login == Login && u.Password == Password && u.IsActive);

            if (user != null)
            {
                UserSession.CurrentUser = user;

                var logService = new LogService();
                logService.AddLog(new SystemLog
                {
                    UserLogin = user.Login,
                    Action = "Вход в систему",
                    Details = $"Успешная авторизация. Роль: {user.Role}"
                });

                var mainWindow = new MainWindow();
                mainWindow.Show();

                var loginWindow = Application.Current.Windows
                    .Cast<Window>()
                    .FirstOrDefault(w => w is LoginView);
                loginWindow?.Close();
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