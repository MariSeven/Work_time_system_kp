using System.Windows;

namespace Work_time_system.Views
{
    /// <summary>
    /// Главное окно системы (личный кабинет пользователя).
    /// Содержит рабочую область с динамически сменяемым контентом
    /// и навигационное меню, формируемое в зависимости от роли пользователя.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Инициализация компонентов главного окна.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}