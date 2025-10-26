using System.Windows;

namespace DemoWpf
{
    public partial class DetailsPage : Window
    {
        public DetailsPage(MainViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }
    }
}
