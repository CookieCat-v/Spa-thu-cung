using QuanLy.Commands;
using QuanLy.Models;
using QuanLy.Services;
using QuanLy.Views;
using QuanLy.Views.Pages;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using QuanLy.Data;

namespace QuanLy.ViewModels
{
    public class CustomerDashboardViewModel : INotifyPropertyChanged
    {
        private readonly int _customerId;
        private BookingRequest _selectedBooking = new BookingRequest();
        private readonly ServiceSelectionViewModel _serviceSelectionVM;
        private readonly IWindowService _windowService;
        private readonly AppDbContext _context;


        public AsyncRelayCommand BookAppointmentCommand { get; set; }
        public RelayCommand LogOutCommand { get; set; }
       
        private AppointmentService _appointmentService;
        public BookingRequest SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                if (_selectedBooking != null)
                    _selectedBooking.PropertyChanged -= Booking_PropertyChanged;
                _selectedBooking = value;
                if (_selectedBooking != null)
                    _selectedBooking.PropertyChanged += Booking_PropertyChanged;
                OnPropertyChanged();
                BookAppointmentCommand.RaiseCanExecuteChanged();
            }
        }

        public CustomerDashboardViewModel(
    int customerId,
    AppointmentService appointmentService,
    IWindowService windowService,
    ServiceSelectionViewModel serviceSelectionVM,
    AppDbContext context)
        {
            _customerId = customerId;

            _appointmentService = appointmentService;
            _serviceSelectionVM = serviceSelectionVM;
            _windowService = windowService;
            _context = context;

            BookAppointmentCommand = new AsyncRelayCommand(
                async () => await BookAppointment(),
                CanBookAppointment);

            LogOutCommand = new RelayCommand(execute: _ => LogOut());

            _selectedBooking.PropertyChanged += Booking_PropertyChanged;
            _serviceSelectionVM.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(
                    ServiceSelectionViewModel.HasSelectedServices))
                {
                    BookAppointmentCommand.RaiseCanExecuteChanged();
                }
            };
        }
        private bool CanBookAppointment()
        {
            if (string.IsNullOrWhiteSpace(_selectedBooking.PetName)
                || _selectedBooking.AppointmentDate == default
                || !_serviceSelectionVM.HasSelectedServices
                || !TimeSpan.TryParseExact(_selectedBooking.StartTime.Trim(), new[] { @"h\:mm", @"hh\:mm" },
                    System.Globalization.CultureInfo.InvariantCulture, out var startTime))
                return false;

            return _selectedBooking.AppointmentDate.Date.Add(startTime) > DateTime.Now;
        }
        public void ShowAppointments(Window owner)
        {
            var window = new CustomerAppointmentsWindow(_context, _customerId)
            {
                Owner = owner
            };
            window.ShowDialog();
        }

        private void LogOut()
        {

            _windowService.ShowLoginWindow();


        }
        private void Booking_PropertyChanged(object? sender,PropertyChangedEventArgs e)
        {

            BookAppointmentCommand.RaiseCanExecuteChanged();
        }
        private async Task BookAppointment()
        {
            if (!_serviceSelectionVM.ValidateSelection())
                return;

            if (!TimeSpan.TryParseExact(_selectedBooking.StartTime.Trim(), new[] { @"h\:mm", @"hh\:mm" },
                    System.Globalization.CultureInfo.InvariantCulture, out var startTime)
                || startTime < TimeSpan.Zero || startTime >= TimeSpan.FromDays(1))
            {
                MessageBox.Show("Enter a valid start time in HH:mm format.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var request = new BookingRequest
            {
                CustomerId = _customerId,
                PetName = _selectedBooking.PetName,
                PetTypeId = _selectedBooking.PetTypeId,
                PetTypeName = _selectedBooking.PetTypeName,
                Breed = _selectedBooking.Breed,

                AppointmentDate = _selectedBooking.AppointmentDate.Date.Add(startTime),
                StartTime = _selectedBooking.StartTime,
                Notes = _selectedBooking.Notes,

                ServiceIds = _serviceSelectionVM.SelectedServiceIds
            };

            try
            {
                await _appointmentService.AddAppointmentAsync(request);
                MessageBox.Show("Appointment request submitted. Staff will review it shortly.",
                    "Request Submitted", MessageBoxButton.OK, MessageBoxImage.Information);
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to submit appointment request: {ex.Message}", "Booking Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Clear()
        {
            SelectedBooking = new BookingRequest();
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
