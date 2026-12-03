using System.Windows.Controls;

namespace Work_time_system.Pages
{
    /// <summary>
    /// Страница управления пользователями.
    /// Предназначена для системного администратора.
    /// Позволяет добавлять, редактировать и удалять учётные записи,
    /// а также назначать роли и привязывать сотрудников к отделам.
    /// </summary>
    public partial class UsersManagementPage : UserControl
    {
        /// <summary>
        /// Инициализация компонентов страницы.
        /// </summary>
        public UsersManagementPage()
        {
            InitializeComponent();
        }
    }
}