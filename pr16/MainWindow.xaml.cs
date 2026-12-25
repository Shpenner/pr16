using System.Windows;

namespace pr16
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            frame.Navigate(new Pages.Statement());
        }
    }
}
