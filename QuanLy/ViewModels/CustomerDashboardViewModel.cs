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

namespace QuanLy.ViewModels
{
    public class CustomerDashboardViewModel : INotifyPropertyChanged
    {
        private readonly int _customerId;
        private BookingRequest _selectedBooking = new BookingRequest();
        private readonly ServiceSelectionViewModel _serviceSelectionVM;
        private readonly IWindowService _windowService;

        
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
    ServiceSelectionViewModel serviceSelectionVM)
        {
            _customerId = customerId;

            _appointmentService = appointmentService;
            _serviceSelectionVM = serviceSelectionVM;
            _windowService = windowService;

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
                && _selectedBooking.AppointmentDate != default
                && _serviceSelectionVM.HasSelectedServices;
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
