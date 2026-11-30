using System.Windows;
using System.Windows.Controls;
using Work_time_system.ViewModels;

namespace Work_time_system.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();

            if (DataContext is LoginViewModel vm)
            {
                vm.ClearPasswordRequested += () => PasswordBox.Clear();
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
            {
                vm.Password = ((PasswordBox)sender).Password;
            }
        }
    }
}