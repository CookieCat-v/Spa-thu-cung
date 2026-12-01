using QuanLy.Data;
using QuanLy.Models;
using System;
using System.Linq;
using System.Windows;

namespace QuanLy.ViewModels
{
    public class CustomerRegisterViewModel : ViewModelBase
    {
        private readonly AppDbContext _context;

        public event Action<User>? RegisterSuccess;

        private string _cccd = "";
        public string CCCD
        {
            get => _cccd;
            set
            {
                if (SetProperty(ref _cccd, value))
                    RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        private string _fullName = "";
        public string FullName
        {
            get => _fullName;
            set
            {
                if (SetProperty(ref _fullName, value))
                    RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        private string _phone = "";
        public string Phone
        {
            get => _phone;
            set
            {
                if (SetProperty(ref _phone, value))
                    RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        private string _autoPetId = "PET001";
        public string AutoPetId
        {
            get => _autoPetId;
            set => SetProperty(ref _autoPetId, value);
        }

        private string _petName = "";
        public string PetName
        {
            get => _petName;
            set
            {
                if (SetProperty(ref _petName, value))
                    RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        private string _petNote = "";
        public string PetNote
        {
            get => _petNote;
            set => SetProperty(ref _petNote, value);
        }

        public RelayCommand RegisterCommand { get; }
        public RelayCommand ClearCommand { get; }

        public CustomerRegisterViewModel(AppDbContext context)
        {
            _context = context;
            AutoPetId = GenerateNextPetId();

            RegisterCommand = new RelayCommand(
                execute: _ => Register(),
                canExecute: _ => !string.IsNullOrWhiteSpace(CCCD) &&
                                 !string.IsNullOrWhiteSpace(FullName) &&
                                 !string.IsNullOrWhiteSpace(Phone) &&
                                 !string.IsNullOrWhiteSpace(PetName)
            );

            ClearCommand = new RelayCommand(
                execute: _ => Clear()
            );
        }

        private string GenerateNextPetId()
        {
            var existingIds = _context.Pets.Select(p => p.PetId).ToList();
            int nextNumber = existingIds.Count + 1;
            string candidateId = $"PET{nextNumber:D3}";

            while (existingIds.Contains(candidateId))
            {
                nextNumber++;
                candidateId = $"PET{nextNumber:D3}";
            }
            return candidateId;
        }

        private void Register()
        {
            string cleanCCCD = CCCD.Trim();
            string cleanPhone = Phone.Trim();

            if (_context.Customers.Any(c => c.CCCD == cleanCCCD) || _context.Users.Any(u => u.Username == cleanCCCD))
            {
                MessageBox.Show("Căn cước công dân này đã tồn tại trong hệ thống!", "Trùng khóa chính", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string generatedId = GenerateNextPetId();

            var newCustomer = new Customer
            {
                CCCD = cleanCCCD,
                FullName = FullName.Trim(),
                Phone = cleanPhone
            };

            var newPet = new Pet
            {
                PetId = generatedId,
                PetName = PetName.Trim(),
                OwnerName = newCustomer.FullName,
                Phone = cleanPhone,
                PetNote = PetNote.Trim(),
                CustomerCCCD = cleanCCCD
            };

            var newUserAccount = new User
            {
                Username = cleanCCCD,
                Password = cleanPhone,
                Role = UserRole.Customer
            };

            _context.Customers.Add(newCustomer);
            _context.Pets.Add(newPet);
            _context.Users.Add(newUserAccount);
            _context.SaveChanges();

            MessageBox.Show(
                $"Đăng ký thành công!\n- Mã thú cưng: {generatedId}\n- Tài khoản đăng nhập: {cleanCCCD}\n- Mật khẩu mặc định (SĐT): {cleanPhone}",
                "Hoàn tất",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            RegisterSuccess?.Invoke(newUserAccount);
        }

        private void Clear()
        {
            CCCD = "";
            FullName = "";
            Phone = "";
            PetName = "";
            PetNote = "";
            AutoPetId = GenerateNextPetId();
        }
    }
}