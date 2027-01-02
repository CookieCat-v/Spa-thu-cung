using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using QuanLy.Models;
using QuanLy.Services;

namespace QuanLy.ViewModels
{
    public class AppointmentDetailViewModel : INotifyPropertyChanged
    {
        private readonly Appointment _original;
        private readonly AppointmentService _service;
        private Pet? _selectedPet;

        public event Action? RequestClose;
        public event Action? AddPetRequested;
        public event PropertyChangedEventHandler? PropertyChanged;

        public AppointmentDetailViewModel(Appointment appointment, AppointmentService appointmentService)
        {
            _service = appointmentService;
            _original = _service.GetById(appointment.AppointmentId) ?? appointment;

            CustomerName = _original.CustomerName;
            Phone = _original.Phone;
            Email = _original.Email;
            AppointmentDate = _original.AppointmentDate;
            Status = _original.Status;
            Notes = _original.Notes;

            Pets = new ObservableCollection<Pet>(_service.GetPets(_original.CustomerId));
            _selectedPet = Pets.FirstOrDefault(p => p.PetId == _original.PetId);

            Groomers = _service.GetGroomers();
            var assignedDetail = _original.Details.FirstOrDefault(d => d.EmployeeId != null);
            var assignedId = assignedDetail?.EmployeeId;
            SelectedGroomer = Groomers.FirstOrDefault(g => g.EmployeeId == assignedId);
            if (assignedDetail?.Employee != null && !assignedDetail.Employee.IsActive
                && (_original.Status == "Pending" || _original.Status == "Confirmed"))
            {
                InactiveAssignedEmployeeWarning =
                    $"Nhân viên hiện tại \"{assignedDetail.Employee.FullName}\" đã ngừng hoạt động — vui lòng chọn nhân viên khác để phân công lại.";
            }


            SaveCommand = new RelayCommand(_ => Save(Status));
            ConfirmCommand = new RelayCommand(_ => ChangeStatus("Confirmed"));
            CompleteCommand = new RelayCommand(_ => ChangeStatus("Completed"));
            CancelCommand = new RelayCommand(_ => ChangeStatus("Cancelled"));
            DeleteCommand = new RelayCommand(_ => Delete());
            AddPetCommand = new RelayCommand(_ => AddPetRequested?.Invoke());
        }

        // Các ô nhập giữ bản nháp, chỉ ghi xuống DB khi bấm Save/Confirm
        public List<GroomerOption> Groomers { get; }
        public GroomerOption? SelectedGroomer { get; set; }
        public string? InactiveAssignedEmployeeWarning { get; }
        public Visibility InactiveAssignedEmployeeWarningVisibility =>
            Show(!string.IsNullOrEmpty(InactiveAssignedEmployeeWarning));
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; }
        public string? Notes { get; set; }

        public int AppointmentId => _original.AppointmentId;
        public int CustomerId => _original.CustomerId;
        public DateTime CreatedAt => _original.CreatedAt;
        public string? RequestedPetName => _original.RequestedPetName;
        public IEnumerable<AppointmentDetail> Details => _original.Details;
        public decimal Total => _original.Details.Sum(d => d.TotalPrice);
        public ObservableCollection<Pet> Pets { get; }

        public Pet? SelectedPet
        {
            get => _selectedPet;
            set
            {
                _selectedPet = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedPet)));
            }
        }

        public RelayCommand SaveCommand { get; }
        public RelayCommand ConfirmCommand { get; }
        public RelayCommand CompleteCommand { get; }
        public RelayCommand CancelCommand { get; }

        private static Visibility Show(bool visible) =>
            visible ? Visibility.Visible : Visibility.Collapsed;

        public Visibility ConfirmVisibility => Show(Status == "Pending");
        public Visibility CompleteVisibility => Show(Status == "Confirmed");
        public Visibility CancelVisibility => Show(Status == "Pending" || Status == "Confirmed");
        public string CancelText => Status == "Pending" ? "Từ chối lịch" : "Hủy hẹn";

        private void ChangeStatus(string newStatus)
        {
            if (newStatus == "Cancelled" &&
                MessageBox.Show($"{CancelText}?", "Xác nhận",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            Save(newStatus);
        }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand AddPetCommand { get; }

        public List<PetType> GetPetTypes() => _service.GetPetTypes();

        public string? RequestedPetType => _original.RequestedPetType;

        public int GetOrAddPetType(string name) => _service.GetOrAddPetType(name);
        public void AddPet(Pet pet)
        {
            pet.CustomerId = CustomerId;
            _service.AddPet(pet);
            var saved = _service.GetPets(CustomerId).First(p => p.PetId == pet.PetId);
            Pets.Add(saved);
            SelectedPet = saved;
        }

        private void Save(string status)
        {
            if (string.IsNullOrWhiteSpace(CustomerName) || string.IsNullOrWhiteSpace(Phone))
            {
                MessageBox.Show("Vui lòng nhập tên và số điện thoại.");
                return;
            }
            if ((status == "Confirmed" || status == "Completed") && SelectedPet == null)
            {
                MessageBox.Show("Hãy chọn thú cưng trước khi xác nhận.");
                return;
            }
            try
            {
                _service.UpdateAppointment(new Appointment
                {
                    AppointmentId = AppointmentId,
                    CustomerName = CustomerName.Trim(),
                    Phone = Phone.Trim(),
                    Email = Email?.Trim(),
                    AppointmentDate = AppointmentDate,
                    Status = status,
                    Notes = Notes,
                    PetId = SelectedPet?.PetId
                }, SelectedGroomer?.EmployeeId);
                MessageBox.Show("Đã lưu lịch hẹn.");
                RequestClose?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lưu thất bại: {ex.Message}");
            }
        }

        private void Delete()
        {
            if (MessageBox.Show("Xóa lịch hẹn này?", "Xác nhận", MessageBoxButton.YesNo,
                    MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            try
            {
                _service.DeleteAppointment(_original);
                RequestClose?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa thất bại: {ex.Message}");
            }
        }
    }
}