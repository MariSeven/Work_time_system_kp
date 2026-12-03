using System.Linq;
using System.Windows;
using Work_time_system.Models;
using Work_time_system.Services;

namespace Work_time_system.Views
{
    /// <summary>
    /// Модальное окно добавления и редактирования учётной записи пользователя.
    /// Используется администратором для создания новых пользователей,
    /// изменения их ролей, привязки к отделам и блокировки.
    /// </summary>
    public partial class AddEditUserWindow : Window
    {
        private User _user;
        private bool _isNew;
        private readonly UserService _userService = new UserService();

        /// <summary>
        /// Конструктор для редактирования существующего пользователя.
        /// </summary>
        /// <param name="user">Объект пользователя, данные которого будут отредактированы.</param>
        public AddEditUserWindow(User user)
        {
            InitializeComponent();
            _user = user;
            _isNew = false;
            Title = "Редактирование пользователя";
            LoadData();
        }

        /// <summary>
        /// Конструктор для создания нового пользователя.
        /// Инициализирует пустой объект с флагом активности.
        /// </summary>
        public AddEditUserWindow()
        {
            InitializeComponent();
            _user = new User { IsActive = true };
            _isNew = true;
            Title = "Новый пользователь";
            LoadData();
        }

        /// <summary>
        /// Заполняет элементы управления данными пользователя:
        /// ФИО, логин, пароль, роль, отдел и статус активности.
        /// </summary>
        private void LoadData()
        {
            TxtFullName.Text = _user.FullName;
            TxtLogin.Text = _user.Login;
            TxtPassword.Text = _user.Password;
            ChkIsActive.IsChecked = _user.IsActive;

            CmbRole.ItemsSource = System.Enum.GetValues(typeof(UserRole)).Cast<UserRole>();
            CmbRole.SelectedItem = _user.Role;

            var departments = _userService.GetDepartments();
            CmbDepartment.ItemsSource = departments;
            CmbDepartment.DisplayMemberPath = "Name";
            CmbDepartment.SelectedValuePath = "Id";
            CmbDepartment.SelectedValue = _user.DepartmentId;
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Сохранить".
        /// Считывает данные из элементов управления, обновляет объект пользователя
        /// и сохраняет изменения через UserService.
        /// Возвращает DialogResult = true для уведомления вызывающей стороны об успехе.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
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

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена".
        /// Закрывает окно без сохранения изменений.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}