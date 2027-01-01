using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using QuanLy.Models;
using QuanLy.ViewModels;

namespace QuanLy.Views
{
    public partial class AppopintmentDetailWindow : Window
    {
        public AppopintmentDetailWindow(AppointmentDetailViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
            vm.RequestClose += Close;
            vm.AddPetRequested += () =>
                new AddPetWindow(vm) { Owner = this }.ShowDialog();
        }
    }
}