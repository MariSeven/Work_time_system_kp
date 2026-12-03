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

            // По умолчанию показываем главную страницу
            Navigate("Главная");
        }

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

        private void Navigate(string page)
        {
            PageTitle = page;

            // Здесь создаём нужную страницу в зависимости от названия
            switch (page)
            {
                case "Главная":
                    CurrentPage = new HomePage();
                    break;
                case "Отметки времени":
                    CurrentPage = new TimeTrackingPage();
                    break;
                case "Мой график":
                    CurrentPage = new PlaceholderPage("Мой график", "Здесь будет отображаться ваш график работы на месяц.");
                    break;
                case "Мои заявки":
                    CurrentPage = new MyRequestsPage();
                    break;

                case "Заявки сотрудников":
                    CurrentPage = new ApproveRequestsPage();
                    break;
                case "История часов":
                    CurrentPage = new PlaceholderPage("История часов", "Здесь будет статистика отработанных часов по месяцам.");
                    break;
                case "Список подчинённых":
                    CurrentPage = new SubordinatesPage();
                    break;
                case "Табели отдела":
                    CurrentPage = new PlaceholderPage("Табели отдела", "Здесь будут табели учёта рабочего времени отдела.");
                    break;
                case "Отчёт по отделу":
                    CurrentPage = new PlaceholderPage("Отчёт по отделу", "Здесь будет сводный отчёт по отделу.");
                    break;
                case "Структура организации":
                    CurrentPage = new PlaceholderPage("Структура организации", "Здесь будет дерево отделов и сотрудников.");
                    break;
                case "Трудовая дисциплина":
                    CurrentPage = new PlaceholderPage("Трудовая дисциплина", "Здесь будут данные о нарушениях дисциплины.");
                    break;
                case "Аналитические отчёты":
                    CurrentPage = new PlaceholderPage("Аналитические отчёты", "Здесь будут графики и аналитика по компании.");
                    break;
                case "Производственный календарь":
                    CurrentPage = new PlaceholderPage("Производственный календарь", "Здесь будет календарь рабочих и выходных дней.");
                    break;
                case "Фонд отпусков":
                    CurrentPage = new PlaceholderPage("Фонд отпусков", "Здесь будет информация об отпусках сотрудников.");
                    break;
                case "Выгрузка отчётов":
                    CurrentPage = new PlaceholderPage("Выгрузка отчётов", "Здесь можно выгрузить отчёты в Excel/PDF.");
                    break;
                case "Управление пользователями":
                    CurrentPage = new PlaceholderPage("Управление пользователями", "Здесь можно добавлять и редактировать пользователей.");
                    break;
                case "Справочники":
                    CurrentPage = new PlaceholderPage("Справочники", "Здесь будут справочники отделов, должностей и т.д.");
                    break;
                case "Системные логи":
                    CurrentPage = new PlaceholderPage("Системные логи", "Здесь будут логи действий пользователей в системе.");
                    break;
                default:
                    CurrentPage = new PlaceholderPage(page, "Страница в разработке.");
                    break;
            }
        }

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