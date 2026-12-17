using System.Windows;

namespace _03._12UP
{
    public partial class MainWindow : Window
    {
        private void PageChanged(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            if (e.Content is System.Windows.Controls.Page page)
            {
                Title = "Обувь — " + page.Title;
            }
        }

        public MainWindow()
        {
            InitializeComponent();
        }
    }
}
