using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace QuanLy.ViewModels
{
    public class CustomerListViewModel : ViewModelBase
    {
        private ObservableCollection<Customer> _customers = new();
        public ObservableCollection<Customer> Customers
        {
            get => _customers;
            set => SetProperty(ref _customers, value);
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    LoadCustomers();
            }
        }

        public RelayCommand RefreshCommand { get; }

        public CustomerListViewModel()
        {
            RefreshCommand = new RelayCommand(_ => LoadCustomers());
            LoadCustomers();
        }

        // Tải danh sách khách hàng từ bảng Customers kèm thông tin thú cưng
        public void LoadCustomers()
        {
            using (var context = new AppDbContext())
            {
                var query = context.Customers
                                   .Include(c => c.Pets)
                                   .AsQueryable();

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    string keyword = SearchText.Trim().ToLower();
                    query = query.Where(c => c.CCCD.ToLower().Contains(keyword) ||
                                             c.FullName.ToLower().Contains(keyword) ||
                                             c.Phone.Contains(keyword));
                }

                Customers = new ObservableCollection<Customer>(query.ToList());
            }
        }
    }
}