
using QuanLy.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;

namespace QuanLy.ViewModels
{
    public class ServiceSelectionViewModel : INotifyPropertyChanged
    {
        private readonly ServiceCatalogService _serviceCatalog;

        public ObservableCollection<ServiceItemViewModel> Services
        { get; } = new();

        private bool _isLoading;

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        private string _errorMessage = "";

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public ServiceSelectionViewModel(
            ServiceCatalogService serviceCatalog)
        {
            _serviceCatalog = serviceCatalog;
        }

        // Tải dữ liệu dịch vụ
        public async Task LoadServicesAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = "";

                var services =
                    await _serviceCatalog.GetActiveServicesAsync();

                Services.Clear();

                foreach (var service in services)
                {
                    var item = new ServiceItemViewModel(service);

                    item.PropertyChanged += Service_PropertyChanged;

                    Services.Add(item);
                }

                OnPropertyChanged(nameof(TotalPrice));
                OnPropertyChanged(nameof(SelectedServices));
                OnPropertyChanged(nameof(SelectedServiceIds));
            }
            catch (Exception ex)
            {
                ErrorMessage = "Cannot load services: " + ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Khi người dùng chọn hoặc bỏ chọn dịch vụ
        private void Service_PropertyChanged(
            object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ServiceItemViewModel.IsSelected))
            {
                OnPropertyChanged(nameof(TotalPrice));
                OnPropertyChanged(nameof(TotalDuration));
                OnPropertyChanged(nameof(HasSelectedServices));
                OnPropertyChanged(nameof(SelectedServiceCount));
                OnPropertyChanged(nameof(SelectedServices));
                OnPropertyChanged(nameof(SelectedServiceIds));
                OnPropertyChanged(nameof(HasSelectedServices));
            }
        }

        public int SelectedServiceCount => SelectedServices.Count();

        // Danh sách dịch vụ đã chọn
        public IEnumerable<ServiceItemViewModel> SelectedServices =>
            Services.Where(s => s.IsSelected);

        // Danh sách ID để lưu vào BookingRequest
        public List<int> SelectedServiceIds =>
            SelectedServices.Select(s => s.ServiceId).ToList();

        // Tổng tiền
        public decimal TotalPrice =>
            SelectedServices.Sum(s => s.Price);

        // Tổng thời gian dự kiến
        public int TotalDuration =>
            SelectedServices.Sum(s => s.Duration);

        public bool HasSelectedServices =>
            Services.Any(s => s.IsSelected);

        public bool ValidateSelection()
        {
            if (!HasSelectedServices)
            {
                ErrorMessage = "Please select at least one service.";
                return false;
            }

            ErrorMessage = "";
            return true;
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
