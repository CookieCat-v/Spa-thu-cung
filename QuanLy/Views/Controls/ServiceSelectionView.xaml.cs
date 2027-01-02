using QuanLy.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace QuanLy.Views.Controls
{
    public partial class ServiceSelectionView : UserControl
    {
        private readonly ServiceSelectionViewModel _vm;

        public ServiceSelectionView(
            ServiceSelectionViewModel vm)
        {
            InitializeComponent();

            _vm = vm;
            DataContext = _vm;

            Loaded += ServiceSelectionView_Loaded;
        }

        private async void ServiceSelectionView_Loaded(
            object sender, RoutedEventArgs e)
        {
            await _vm.LoadServicesAsync();
        }
    }
}