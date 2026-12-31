using Microsoft.Extensions.DependencyInjection;
using QuanLy.Models;
using QuanLy.Services;
using QuanLy.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanLy.Views.Pages
{
    /// <summary>
    /// Interaction logic for AppointmentPage.xaml
    /// </summary>
    public partial class AppointmentPage : Page
    {
        private ObservableCollection<Appointment> _appointments;
        private ICollectionView _appointmentView;
        private readonly IServiceProvider _services;
        private readonly AppointmentService _appointmentService;

        public AppointmentPage( AppointmentService appointmentService , IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
            _appointmentService = appointmentService;
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            _appointments = new ObservableCollection<Appointment>(_appointmentService.GetAppointment()); 

            _appointmentView =
                CollectionViewSource.GetDefaultView(_appointments);

            AppointmentGrid.ItemsSource = _appointmentView;
        }
        private void OpenAppointmentDetail(Appointment appointment)
        {
            var vm = ActivatorUtilities.CreateInstance<
                   AppointmentDetailViewModel>(
                       _services,
                       appointment);

            var window = new AppopintmentDetailWindow(vm);

            window.Owner = Application.Current.MainWindow;
            window.ShowDialog();

            LoadAppointments();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_appointmentView == null) return;

            string keyword = SearchTextBox.Text.Trim();
            string status = (StatusFilter.SelectedItem as ComboBoxItem)
                ?.Content?.ToString() ?? "All Status";

            bool Has(string? text) =>
                text?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true;

            _appointmentView.Filter = obj =>
                obj is Appointment a
                && (keyword == "" || Has(a.CustomerName) || Has(a.Phone)
                    || Has(a.Pet?.PetName) || Has(a.RequestedPetName))
                && (status == "All Status" || a.Status == status);
        }

        private void SearchTextBox_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void StatusFilter_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (_appointmentView != null)
                ApplyFilter();
        }

        private void Refresh_Click(
            object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            StatusFilter.SelectedIndex = 0;

            LoadAppointments();

        }

        private void AppointmentGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (AppointmentGrid.SelectedItem is Appointment appointment)
                OpenAppointmentDetail(appointment);
        }
    }
}
