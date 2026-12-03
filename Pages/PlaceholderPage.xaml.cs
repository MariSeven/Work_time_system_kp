using System.Windows.Controls;

namespace Work_time_system.Pages
{
    /// <summary>
    /// Универсальная страница-заглушка.
    /// Используется для разделов, функционал которых
    /// находится в стадии разработки.
    /// Отображает название раздела и краткое описание.
    /// </summary>
    public partial class PlaceholderPage : UserControl
    {
        /// <summary>
        /// Инициализация компонентов страницы с заданным заголовком и описанием.
        /// </summary>
        /// <param name="title">Название раздела.</param>
        /// <param name="description">Краткое описание содержимого раздела.</param>
        public PlaceholderPage(string title, string description)
        {
            InitializeComponent();
            TitleText.Text = title;
            DescriptionText.Text = description;
        }
    }
}