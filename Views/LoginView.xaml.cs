using System.Windows;
using System.Windows.Controls;
using Work_time_system.ViewModels;

namespace Work_time_system.Views
{
    /// <summary>
    /// Окно авторизации пользователя.
    /// Предоставляет поля ввода логина и пароля,
    /// отображает сообщение об ошибке при невалидных данных.
    /// Связывает поле PasswordBox с ViewModel через обработчик события PasswordChanged,
    /// так как PasswordBox не поддерживает привязку данных из соображений безопасности.
    /// </summary>
    public partial class LoginView : Window
    {
        /// <summary>
        /// Инициализация компонентов окна и подписка на событие очистки пароля.
        /// </summary>
        public LoginView()
        {
            InitializeComponent();

            if (DataContext is LoginViewModel vm)
            {
                vm.ClearPasswordRequested += () => PasswordBox.Clear();
            }
        }

        /// <summary>
        /// Обработчик изменения содержимого поля пароля.
        /// Передаёт введённое значение в свойство Password ViewModel,
        /// обеспечивая двустороннюю связь между View и ViewModel.
        /// </summary>
        /// <param name="sender">Источник события (PasswordBox).</param>
        /// <param name="e">Аргументы события.</param>
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
            {
                vm.Password = ((PasswordBox)sender).Password;
            }
        }
    }
}