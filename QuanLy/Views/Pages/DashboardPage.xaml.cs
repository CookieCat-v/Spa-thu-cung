using QuanLy.Models;
using QuanLy.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Microsoft.Extensions.DependencyInjection;
using QuanLy.ViewModels;

namespace QuanLy.Views.Pages
{
    /// <summary>
    /// Interaction logic for DashboardPage.xaml
    /// </summary>
    
    public partial class DashboardPage : Page
    {
        private readonly AppointmentService _appointmentService;

        private readonly IServiceProvider _services;

        public DashboardPage(AppointmentService appointmentService, IServiceProvider services)
        {
            InitializeComponent();
            _appointmentService = appointmentService;
            _services = services;
            LoadRecentAppointments();
        }

        private void RecentAppointmentsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (RecentAppointmentsGrid.SelectedItem is not Appointment appointment) return;

            var vm = ActivatorUtilities.CreateInstance<AppointmentDetailViewModel>(_services, appointment);
            new AppopintmentDetailWindow(vm) { Owner = Window.GetWindow(this) }.ShowDialog();
            LoadRecentAppointments();
        }

        private void LoadRecentAppointments()
        {
            var all = _appointmentService.GetAppointment();
            var active = all.Where(a => a.Status != "Cancelled").ToList();

            TotalText.Text = active.Count.ToString();
            PendingText.Text = active.Count(a => a.Status == "Pending").ToString();
            CompletedText.Text = active.Count(a => a.Status == "Completed").ToString();
            TodayText.Text = active.Count(a =>
                a.AppointmentDate.Date == DateTime.Today &&
                (a.Status == "Confirmed" || a.Status == "Completed")).ToString();

            RecentAppointmentsGrid.ItemsSource = all.Take(5).ToList();
        }
    }
}
