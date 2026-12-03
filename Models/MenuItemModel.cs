using System.Windows.Input;

namespace Work_time_system.Models
{
    /// <summary>
    /// Элемент навигационного меню личного кабинета.
    /// </summary>
    public class MenuItemModel
    {
        public string Title { get; set; }
        public ICommand Command { get; set; }
        public object CommandParameter { get; set; }
        public bool IsLogout { get; set; }
    }
}