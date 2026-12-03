using System.Windows.Controls;

namespace Work_time_system.Pages
{
    public partial class PlaceholderPage : UserControl
    {
        public PlaceholderPage(string title, string description)
        {
            InitializeComponent();
            TitleText.Text = title;
            DescriptionText.Text = description;
        }
    }
}