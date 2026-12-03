using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Work_time_system.ViewModels
{
    /// <summary>
    /// Базовый класс для всех ViewModel.
    /// Реализует интерфейс INotifyPropertyChanged для уведомления UI об изменениях свойств.
    /// </summary>
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}