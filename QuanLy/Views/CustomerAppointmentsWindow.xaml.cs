using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using System.Windows;

namespace QuanLy.Views
{
    public partial class CustomerAppointmentsWindow : Window
    {
        public CustomerAppointmentsWindow(AppDbContext context, int customerId)
        {
            InitializeComponent();
            AppointmentsGrid.ItemsSource = context.Appointments
                .AsNoTracking()
                .Where(appointment => appointment.CustomerId == customerId)
                .OrderByDescending(appointment => appointment.CreatedAt)
                .ToList();
        }
    }
}
