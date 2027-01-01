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
            return !string.IsNullOrWhiteSpace(_selectedBooking.CustomerName)
                && !string.IsNullOrWhiteSpace(_selectedBooking.Phone)
                && !string.IsNullOrWhiteSpace(_selectedBooking.PetName)
                && _selectedBooking.AppointmentDate != default
                && _serviceSelectionVM.HasSelectedServices;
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

            var request = new BookingRequest
            {
                CustomerId = _customerId,

                CustomerName = _selectedBooking.CustomerName,
                Phone = _selectedBooking.Phone,
                Email = _selectedBooking.Email,
                PetName = _selectedBooking.PetName,
                PetTypeId = _selectedBooking.PetTypeId,
                PetTypeName = _selectedBooking.PetTypeName,
                Breed = _selectedBooking.Breed,

                AppointmentDate = _selectedBooking.AppointmentDate,
                Notes = _selectedBooking.Notes,

                ServiceIds = _serviceSelectionVM.SelectedServiceIds
            };

            await _appointmentService.AddAppointmentAsync(request);

            Clear();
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
