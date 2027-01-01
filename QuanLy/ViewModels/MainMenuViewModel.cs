using Microsoft.Xaml.Behaviors.Core;
using QuanLy.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;

namespace QuanLy.ViewModels
{
    public class MainMenuViewModel : INotifyPropertyChanged
    {
        public event Action<string>? NavigationRequested;
        public RelayCommand NavigationCommand { get; }
        private string _selectedPage = "Dashboard";
        private User? _currentUser;

        public User? CurrentUser
        {
            get => _currentUser;
            set
            {
                if (_currentUser != value)
                {
                    _currentUser = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsManager));
                    OnPropertyChanged(nameof(EmployeesMenuVisibility));
                    OnPropertyChanged(nameof(DisplayName));
                    OnPropertyChanged(nameof(RoleLabel));
                }
            }
        }

        public bool IsManager => CurrentUser?.Role == UserRole.Manager;

        public Visibility EmployeesMenuVisibility =>
            IsManager ? Visibility.Visible : Visibility.Collapsed;

        public string DisplayName =>
            string.IsNullOrWhiteSpace(CurrentUser?.Username) ? "Employee" : CurrentUser.Username;

        public string RoleLabel => CurrentUser?.Role switch
        {
            UserRole.Manager => "Manager Account",
            _ => "Staff Account"
        };

        public string SelectedPage
        {
            get => _selectedPage;
            set
            {
                if (_selectedPage != value)
                {
                    _selectedPage = value;
                    OnPropertyChanged();
                }
            }
        }

        public MainMenuViewModel()
        {
            NavigationCommand = new RelayCommand(
                Navigate
                );
        }
        private void Navigate(object? parameter)
        {
            
            if (parameter is not string page) return;
            SelectedPage = page;

           

            NavigationRequested?.Invoke(page);
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
