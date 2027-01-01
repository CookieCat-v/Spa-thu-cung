using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace QuanLy.Models
{
    public class BookingRequest : INotifyPropertyChanged
    {
        private int? _customerId;
        private string _customerName = "";
        private string _phone = "";
        private string? _email;
        private string _petName = "";
        private int _petTypeId;
        private string _petTypeName = "";
        private string? _breed;
        private int? _petId;
        private DateTime _appointmentDate = DateTime.Now.Date;
        private string _startTime = DateTime.Now.AddHours(1).ToString("HH:mm");
        private string? _notes;

        public int? CustomerId
        {
            get => _customerId;
            set => SetProperty(ref _customerId, value);
        }

        public string CustomerName
        {
            get => _customerName;
            set => SetProperty(ref _customerName, value);
        }

        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        public string? Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string PetName
        {
            get => _petName;
            set => SetProperty(ref _petName, value);
        }

        public int PetTypeId
        {
            get => _petTypeId;
            set => SetProperty(ref _petTypeId, value);
        }

        public string PetTypeName
        {
            get => _petTypeName;
            set => SetProperty(ref _petTypeName, value);
        }

        public string? Breed
        {
            get => _breed;
            set => SetProperty(ref _breed, value);
        }

        public int? PetId
        {
            get => _petId;
            set => SetProperty(ref _petId, value);
        }

        public DateTime AppointmentDate
        {
            get => _appointmentDate;
            set => SetProperty(ref _appointmentDate, value);
        }

        public string StartTime
        {
            get => _startTime;
            set => SetProperty(ref _startTime, value);
        }

        public string? Notes
        {
            get => _notes;
            set => SetProperty(ref _notes, value);
        }

        public List<int> ServiceIds { get; set; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(
            ref T field,
            T value,
            [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}