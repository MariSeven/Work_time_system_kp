using System.Windows.Controls;

namespace Work_time_system.Pages
{
    /// <summary>
    /// Страница системных логов (журнал аудита).
    /// Предназначена для системного администратора.
    /// Отображает историю действий пользователей в системе:
    /// входы, изменения настроек, критические события.
    /// </summary>
    public partial class SystemLogsPage : UserControl
    {
        /// <summary>
        /// Инициализация компонентов страницы.
        /// </summary>
        public SystemLogsPage()
        {
            InitializeComponent();
        }
    }
}