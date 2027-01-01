using System.Windows;
using QuanLy.Models;

namespace QuanLy.Views
{
    public partial class PetDetailWindow : Window
    {
        public PetDetailWindow(Pet pet)
        {
            InitializeComponent();
            DataContext = pet;
        }
    }
}
