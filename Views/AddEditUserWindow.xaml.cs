using System.Linq;
using System.Windows;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.Views
{
    public partial class AddEditUserWindow : Window
    {
        private User _user;
        private bool _isNew;
        private readonly UserService _userService = new UserService();

        // Конструктор для редактирования
        public AddEditUserWindow(User user)
        {
            InitializeComponent();
            _user = user;
            _isNew = false;
            Title = "Редактирование пользователя";
            LoadData();
        }

        // Конструктор для создания нового
        public AddEditUserWindow()
        {
            InitializeComponent();
            _user = new User { IsActive = true };
            _isNew = true;
            Title = "Новый пользователь";
            LoadData();
        }

        private void LoadData()
        {
            TxtFullName.Text = _user.FullName;
            TxtLogin.Text = _user.Login;
            TxtPassword.Text = _user.Password;
            ChkIsActive.IsChecked = _user.IsActive;

            // Заполняем роли
            CmbRole.ItemsSource = System.Enum.GetValues(typeof(UserRole)).Cast<UserRole>();
            CmbRole.SelectedItem = _user.Role;

            // Заполняем отделы из DictionaryService (тот же источник, что и в справочниках)
            var dictService = new Services.DictionaryService();
            var departments = dictService.LoadDepartments();

            // Добавляем пункт "Без отдела" для админов/руководителей
            departments.Insert(0, new Models.Department { Id = 0, Name = "— Без отдела —" });

            CmbDepartment.ItemsSource = departments;
            CmbDepartment.DisplayMemberPath = "Name";
            CmbDepartment.SelectedValuePath = "Id";
            CmbDepartment.SelectedValue = _user.DepartmentId;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            _user.FullName = TxtFullName.Text;
            _user.Login = TxtLogin.Text;
            _user.Password = TxtPassword.Text;
            _user.Role = (UserRole)CmbRole.SelectedItem;
            _user.DepartmentId = (int)CmbDepartment.SelectedValue;
            _user.IsActive = ChkIsActive.IsChecked == true;

            if (_isNew)
                _userService.AddUser(_user);
            else
                _userService.UpdateUser(_user);

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}