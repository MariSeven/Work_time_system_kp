using System.Windows.Controls;

namespace Work_time_system.Pages
{
    /// <summary>
    /// Страница формирования отчётов.
    /// Предназначена для HR, руководителя организации и начальника отдела.
    /// Позволяет формировать и выгружать в Excel:
    /// сводный табель учёта рабочего времени,
    /// отчёт по переработкам и график отпусков.
    /// </summary>
    public partial class ReportsPage : UserControl
    {
        /// <summary>
        /// Инициализация компонентов страницы.
        /// </summary>
        public ReportsPage()
        {
            InitializeComponent();
        }
    }
}