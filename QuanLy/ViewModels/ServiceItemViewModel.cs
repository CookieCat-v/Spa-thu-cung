
using QuanLy.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace QuanLy.ViewModels
{
    public class ServiceItemViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;

        public Service Service { get; }

        public int ServiceId => Service.ServiceId;

        public string ServiceName => Service.ServiceName;

        public string? Description => Service.Description;

        public decimal Price => Service.Price;

        public int Duration => Service.Duration;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value)
                    return;

                _isSelected = value;
                OnPropertyChanged();
            }
        }

        public ServiceItemViewModel(Service service)
        {
            Service = service;
        }

        public event PropertyChangedEventHandler?
            PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
