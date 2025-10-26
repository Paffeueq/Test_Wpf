using System.Windows;
namespace DemoWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void BtnDetails_Click(object sender, RoutedEventArgs e)
            {
                var detailsWindow = new DetailsPage((MainViewModel)DataContext);
                detailsWindow.Show();
            }

    }
}
