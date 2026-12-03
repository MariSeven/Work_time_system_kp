using System.Linq;
using System.Windows;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Services;
using Work_time_system.Views;

namespace Work_time_system.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private string _pageTitle = "Главная";

        public User CurrentUser => UserSession.CurrentUser;

        public string PageTitle
        {
            get => _pageTitle;
            set { _pageTitle = value; OnPropertyChanged(); }
        }

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            NavigateCommand = new RelayCommand(Navigate);
            LogoutCommand = new RelayCommand(Logout);
        }

        private void Navigate(object parameter)
        {
            if (parameter is string page)
            {
                PageTitle = page;
                // Здесь потом будет логика переключения контента слева
            }
        }

        private void Logout(object parameter)
        {
            // Очищаем сессию
            UserSession.CurrentUser = null;

            // Открываем окно авторизации
            var loginWindow = new LoginView();
            loginWindow.Show();

            // Закрываем главное окно
            var mainWindow = Application.Current.Windows
                .Cast<Window>()
                .FirstOrDefault(w => w is MainWindow);
            mainWindow?.Close();
        }
    }
}