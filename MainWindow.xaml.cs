using _21.ViewModels;
using System.Windows;
namespace _21
{
    public partial class MainWindow : Window
    {
        MainViewModel vm = new MainViewModel();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void Filter_Checked(object sender, RoutedEventArgs e)
        {
            //проверяем, создана ли viewmodel
            if (vm == null) return;
            //проверяем, созданы ли кнопки
            if (AllFilter != null && AllFilter.IsChecked == true)
                vm.ApplyFilter("All");
            if (PassedFilter != null && PassedFilter.IsChecked == true)
                vm.ApplyFilter("Passed");
            if (FailedFilter != null && FailedFilter.IsChecked == true)
                vm.ApplyFilter("Failed");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}