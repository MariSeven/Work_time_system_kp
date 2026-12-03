using System.Windows.Controls;

namespace Work_time_system.Pages
{
    /// <summary>
    /// Страница списка подчинённых.
    /// Предназначена для начальника отдела.
    /// Отображает сотрудников своего отдела с их текущими статусами
    /// и позволяет выполнять поиск по ФИО и должности.
    /// </summary>
    public partial class SubordinatesPage : UserControl
    {
        /// <summary>
        /// Инициализация компонентов страницы.
        /// </summary>
        public SubordinatesPage()
        {
            InitializeComponent();
        }
    }
}