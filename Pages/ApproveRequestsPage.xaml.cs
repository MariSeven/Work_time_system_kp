using System.Windows.Controls;

namespace Work_time_system.Pages
{
    /// <summary>
    /// Страница "Заявки сотрудников".
    /// Предназначена для согласования или отклонения заявок.
    /// Начальник отдела видит только заявки своего отдела, 
    /// HR и Руководитель — заявки всей организации.
    /// </summary>
    public partial class ApproveRequestsPage : UserControl
    {
        /// <summary>
        /// Инициализация компонентов страницы и привязка данных.
        /// </summary>
        public ApproveRequestsPage()
        {
            InitializeComponent();
        }
    }
}