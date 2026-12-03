using System.Collections.ObjectModel;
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

        public ObservableCollection<MenuItemModel> MenuItems { get; }

        public MainViewModel()
        {
            MenuItems = new ObservableCollection<MenuItemModel>();
            BuildMenu();
        }

        private void BuildMenu()
        {
            MenuItems.Clear();
            var role = CurrentUser?.Role;

            // === Кнопка "Главная" — для всех ===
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

            // === Кнопка "Выйти" — для всех ===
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
                Command = new RelayCommand(Navigate),
                CommandParameter = page
            });
        }

        private void Navigate(object parameter)
        {
            if (parameter is string page)
            {
                PageTitle = page;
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