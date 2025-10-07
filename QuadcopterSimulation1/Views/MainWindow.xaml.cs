using System.Windows;
using QuadcopterSimulation1.ViewModels;

namespace QuadcopterSimulation1.Views
{
    public partial class MainWindow : Window
    {
        private MainViewModel vm;

        public MainWindow()
        {
            InitializeComponent();
            vm = DataContext as MainViewModel;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            vm.Start();
        }
    }
}
