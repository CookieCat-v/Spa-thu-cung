using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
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

namespace QuanLy.Views.Pages
{
    /// <summary>
    /// Interaction logic for DashboardPage.xaml
    /// </summary>
    
    public partial class DashboardPage : Page
    {
        private readonly AppointmentService _appointmentService;
        private readonly AppDbContext _context;
        private readonly User _user;

        public DashboardPage(AppointmentService appointmentService, AppDbContext context, User user)
        {
            InitializeComponent();

            _appointmentService = appointmentService;
            _context = context;
            _user = user;
            bool canManage = user.Role.CanManageEmployees();
            DeleteClosedAppointmentsButton.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            CalculateRevenueButton.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            DashboardRevenueTab.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            LoadRecentAppointments();
            if (canManage)
                LoadRevenue();
        }

        private void LoadRecentAppointments()
        {
            var appointments = _appointmentService.GetAppointment();
            var now = DateTime.Now;
            var today = now.Date;

            TotalAppointmentsText.Text = appointments.Count.ToString();
            PendingAppointmentsText.Text = appointments.Count(appointment =>
                appointment.Status is "Pending" or "Needs Review").ToString();
            CompletedAppointmentsText.Text = appointments.Count(appointment =>
                appointment.Status == "Completed").ToString();
            TodayAppointmentsText.Text = appointments.Count(appointment =>
                appointment.AppointmentDate.Date == today).ToString();

            var activeAndUpcoming = appointments
                .Where(appointment =>
                {
                    if (appointment.Status is "Cancelled" or "Completed")
                        return false;

                    var schedule = appointment.DisplaySchedule;
                    int duration = appointment.Details.Sum(detail => detail.Service?.Duration ?? 0);
                    bool inProgress = appointment.Status == "Confirmed"
                        && schedule <= now
                        && schedule.AddMinutes(duration) >= now;
                    bool upcoming = schedule > now
                        && appointment.Status is ("Pending" or "Needs Review" or "Confirmed" or "Deferred" or "Reschedule Pending");
                    return inProgress || upcoming;
                })
                .OrderBy(appointment => appointment.DisplaySchedule)
                .Take(20)
                .ToList();

            RecentAppointmentsGrid.ItemsSource = new ObservableCollection<Appointment>(activeAndUpcoming);
        }

        private void LoadRevenue()
        {
            var reports = _context.RevenueReports.AsNoTracking()
                .OrderByDescending(report => report.CalculatedAt).ToList();
            DashboardRevenueGrid.ItemsSource = reports;
            DashboardRevenueTotalText.Text = reports.Count == 0
                ? "0 VND"
                : $"{reports[0].TotalAmount:N0} VND";
        }

        private void CalculateRevenue_Click(object sender, RoutedEventArgs e)
        {
            if (!_user.Role.CanManageEmployees())
                return;

            try
            {
                var appointments = _context.Appointments.AsNoTracking()
                    .Include(appointment => appointment.Details)
                    .OrderBy(appointment => appointment.AppointmentId).ToList();
                var report = new RevenueReport
                {
                    CalculatedAt = DateTime.Now,
                    Items = appointments.Select(appointment => new RevenueReportItem
                    {
                        AppointmentIdSnapshot = appointment.AppointmentId,
                        AppointmentDate = appointment.AppointmentDate,
                        CustomerName = appointment.CustomerName,
                        Status = appointment.Status,
                        Amount = appointment.Status == "Completed"
                            ? appointment.Details.Sum(detail => detail.Quantity * detail.UnitPrice)
                            : 0m
                    }).ToList()
                };
                report.TotalAmount = report.Items.Sum(item => item.Amount);
                _context.RevenueReports.Add(report);
                _context.SaveChanges();
                LoadRevenue();
                MessageBox.Show("Revenue was calculated and saved.", "Revenue Saved",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to calculate revenue: {ex.Message}", "Revenue Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteClosedAppointments_Click(object sender, RoutedEventArgs e)
        {
            if (!_user.Role.CanManageEmployees())
                return;

            int completedCount = _context.Appointments.Count(appointment => appointment.Status == "Completed");
            int cancelledCount = _context.Appointments.Count(appointment => appointment.Status == "Cancelled");
            int closedCount = completedCount + cancelledCount;
            if (closedCount == 0)
            {
                MessageBox.Show("There are no completed or cancelled appointments to delete.", "Nothing to Delete",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int remainingCount = _context.Appointments.Count(appointment =>
                appointment.Status != "Completed" && appointment.Status != "Cancelled");
            string warning = remainingCount > 0
                ? $"There are {remainingCount} requests or active appointments. They will remain in the database.\n\n"
                : string.Empty;
            if (MessageBox.Show($"{warning}Delete {completedCount} completed and {cancelledCount} cancelled appointment(s)? Saved revenue reports will be retained.",
                    "Confirm Appointment Cleanup", MessageBoxButton.YesNo, MessageBoxImage.Warning)
                != MessageBoxResult.Yes)
                return;

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.Appointments
                    .Where(appointment => appointment.Status == "Completed" || appointment.Status == "Cancelled")
                    .ExecuteDelete();
                _context.Database.ExecuteSqlRaw(
                    "DELETE FROM sqlite_sequence WHERE name IN ('Appointments', 'AppointmentDetails');");
                transaction.Commit();
                LoadRecentAppointments();
                MessageBox.Show($"Deleted {completedCount} completed and {cancelledCount} cancelled appointment(s). Saved revenue reports were retained.",
                    "Cleanup Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show($"Unable to delete appointments: {ex.Message}", "Cleanup Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
