using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Work_time_system.Commands;
using Work_time_system.Models;
using Work_time_system.Pages;
using Work_time_system.Services;
using Work_time_system.Views;

namespace Work_time_system.ViewModels
{
    /// <summary>
    /// ViewModel главного окна (личного кабинета).
    /// Формирует ролевое навигационное меню и управляет переключением страниц.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private string _pageTitle = "Главная";
        private UserControl _currentPage;

        public User CurrentUser => UserSession.CurrentUser;

        public string PageTitle
        {
            get => _pageTitle;
            set { _pageTitle = value; OnPropertyChanged(); }
        }

        public UserControl CurrentPage
        {
            get => _currentPage;
            set { _currentPage = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MenuItemModel> MenuItems { get; }

        public MainViewModel()
        {
            MenuItems = new ObservableCollection<MenuItemModel>();
            BuildMenu();
            Navigate("Главная");
        }

        /// <summary>
        /// Формирует пункты навигационного меню в зависимости от роли пользователя.
        /// </summary>
        private void BuildMenu()
        {
            MenuItems.Clear();
            var role = CurrentUser?.Role;

            AddMenuItem("Главная", "Главная");

            switch (role)
            {
                case UserRole.Employee:
                    AddMenuItem("Мой график", "Мой график");
                    AddMenuItem("Отметки времени", "Отметки времени");
                    AddMenuItem("Мои заявки", "Мои заявки");
                    AddMenuItem("История часов", "История часов");
                    break;

                case UserRole.DepartmentHead:
                    AddMenuItem("Мой график", "Мой график");
                    AddMenuItem("Отметки времени", "Отметки времени");
                    AddMenuItem("Мои заявки", "Мои заявки");
                    AddMenuItem("История часов", "История часов");
                    AddMenuItem("Список подчинённых", "Список подчинённых");
                    AddMenuItem("Заявки сотрудников", "Заявки сотрудников");
                    AddMenuItem("Табели отдела", "Табели отдела");
                    AddMenuItem("Отчёт по отделу", "Отчёт по отделу");
                    break;

                case UserRole.HR:
                case UserRole.OrganizationHead:
                    AddMenuItem("Структура организации", "Структура организации");
                    AddMenuItem("Трудовая дисциплина", "Трудовая дисциплина");
                    AddMenuItem("Заявки сотрудников", "Заявки сотрудников");
                    AddMenuItem("Аналитические отчёты", "Аналитические отчёты");
                    AddMenuItem("Производственный календарь", "Производственный календарь");
                    AddMenuItem("Фонд отпусков", "Фонд отпусков");
                    AddMenuItem("Выгрузка отчётов", "Выгрузка отчётов");
                    break;

                case UserRole.Admin:
                    AddMenuItem("Управление пользователями", "Управление пользователями");
                    AddMenuItem("Справочники", "Справочники");
                    AddMenuItem("Системные логи", "Системные логи");
                    break;
            }

            MenuItems.Add(new MenuItemModel
            {
                Title = "Выйти",
                Command = new RelayCommand(Logout),
                IsLogout = true
            });
        }

        private void AddMenuItem(string title, string page)
        {
            MenuItems.Add(new MenuItemModel
            {
                Title = title,
                Command = new RelayCommand(o => Navigate(page)),
                CommandParameter = page
            });
        }

        /// <summary>
        /// Переключает отображаемую страницу в зависимости от выбранного пункта меню.
        /// </summary>
        private void Navigate(string page)
        {
            PageTitle = page;

            switch (page)
            {
                case "Главная":
                    CurrentPage = new HomePage();
                    break;
                case "Отметки времени":
                    CurrentPage = new TimeTrackingPage();
                    break;
                case "Мои заявки":
                    CurrentPage = new MyRequestsPage();
                    break;
                case "Заявки сотрудников":
                    CurrentPage = new ApproveRequestsPage();
                    break;
                case "Список подчинённых":
                    CurrentPage = new SubordinatesPage();
                    break;
                case "Выгрузка отчётов":
                    CurrentPage = new ReportsPage();
                    break;
                case "Управление пользователями":
                    CurrentPage = new UsersManagementPage();
                    break;
                case "Справочники":
                    CurrentPage = new DictionariesPage();
                    break;
                case "Системные логи":
                    CurrentPage = new SystemLogsPage();
                    break;
                default:
                    CurrentPage = new PlaceholderPage(page, "Раздел находится в разработке.");
                    break;
            }
        }

        /// <summary>
        /// Выполняет выход из системы: очищает сессию и возвращает на экран авторизации.
        /// </summary>
        private void Logout(object parameter)
        {
            UserSession.CurrentUser = null;

            var loginWindow = new LoginView();
            loginWindow.Show();

            var mainWindow = Application.Current.Windows
                .Cast<Window>()
                .FirstOrDefault(w => w is MainWindow);
            mainWindow?.Close();
        }
    }
}