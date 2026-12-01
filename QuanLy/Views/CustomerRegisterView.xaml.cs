using QuanLy.ViewModels;
using System.Windows.Controls;

namespace QuanLy.Views
{
    public partial class CustomerRegisterView : UserControl
    {
        public CustomerRegisterView(CustomerRegisterViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }
    }
}