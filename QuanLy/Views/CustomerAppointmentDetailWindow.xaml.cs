using QuanLy.Models;
using System.Windows;

namespace QuanLy.Views
{
    public partial class CustomerAppointmentDetailWindow : Window
    {
        public CustomerAppointmentDetailWindow(Appointment appointment)
        {
            InitializeComponent();
            PetText.Text = $"Pet: {appointment.PetNameSnapshot ?? appointment.Pet?.PetName ?? "Not specified"} ({appointment.PetTypeSnapshot ?? appointment.Pet?.PetType?.TypeName ?? "Type not specified"})";
            ScheduleText.Text = $"Appointment: {appointment.AppointmentDate:dd/MM/yyyy HH:mm}"
                + (appointment.ProposedAppointmentDate is DateTime proposed
                    ? $"\nProposed new time (confirmation required): {proposed:dd/MM/yyyy HH:mm}"
                    : string.Empty);
            StatusText.Text = $"Status: {appointment.Status}";
            ServicesText.Text = "Services: " + (appointment.Details.Count == 0
                ? "Not specified"
                : string.Join(", ", appointment.Details.Select(detail => detail.Service?.ServiceName ?? "Service")));
            NotesText.Text = $"Your notes: {appointment.Notes ?? "None"}";
            StaffMessageText.Text = $"Staff response: {appointment.ClerkMessage ?? "No response yet"}";
        }
    }
}
