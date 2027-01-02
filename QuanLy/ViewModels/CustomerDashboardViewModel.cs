using Microsoft.EntityFrameworkCore;
using QuanLy.Commands;
using QuanLy.Data;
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
    ServiceSelectionViewModel serviceSelectionVM, AppDbContext context)
        {
            _customerId = customerId;
            _context = context;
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
            if (!_serviceSelectionVM.ValidateSelection()) return;
            var b = _selectedBooking;

            string? error =
                string.IsNullOrWhiteSpace(b.PetName) ? "Vui lòng nhập tên thú cưng."
                : b.PetType == "Other" && string.IsNullOrWhiteSpace(b.OtherPetType) ? "Vui lòng nhập đó là con gì."
                : !System.Text.RegularExpressions.Regex.IsMatch(b.Phone.Trim(), @"^[0-9]{9,15}$") ? "Số điện thoại không hợp lệ."
                : b.AppointmentDate.Date < DateTime.Today ? "Không thể đặt ngày đã qua."
                : null;

            if (error != null) { MessageBox.Show(error); return; }

            try
            {
                await _appointmentService.AddAppointmentAsync(new BookingRequest
                {
                    CustomerId = _customerId,
                    CustomerName = b.CustomerName,
                    Phone = b.Phone,
                    Email = b.Email,
                    PetName = b.PetName,
                    PetType = b.PetType,
                    OtherPetType = b.OtherPetType,
                    AppointmentDate = b.AppointmentDate,
                    Notes = b.Notes,
                    ServiceIds = _serviceSelectionVM.SelectedServiceIds
                });
                MessageBox.Show("Đặt lịch thành công! Nhân viên sẽ gọi để xác nhận.");
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đặt lịch thất bại: {ex.Message}");
            }
        }

        private void Clear()
        {
            SelectedBooking = new BookingRequest();
            foreach (var item in _serviceSelectionVM.Services)
                item.IsSelected = false;
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
