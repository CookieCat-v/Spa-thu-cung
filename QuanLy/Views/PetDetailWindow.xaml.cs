using QuanLy.Data;
using QuanLy.Models;
using QuanLy.Services;
using System.Windows;

namespace QuanLy.Views
{
    public partial class PetDetailWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly Pet _pet;

        public PetDetailWindow(Pet pet, AppDbContext context, bool canChangeShopStatus = false)
        {
            InitializeComponent();
            _context = context;
            _pet = pet;
            DataContext = pet;
            InShopDetailTag.Visibility = pet.IsInShop ? Visibility.Visible : Visibility.Collapsed;
            UpdateShopStatusButton();
            ShopStatusButton.Visibility = canChangeShopStatus ? Visibility.Visible : Visibility.Collapsed;
        }

        private void UpdateShopStatusButton()
        {
            ShopStatusButton.Content = _pet.IsInShop ? "Mark as Left the Shop" : "Currently at the Shop";
        }

        private void ShopStatus_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tracked = _context.Pets.Find(_pet.PetId)
                    ?? throw new InvalidOperationException("The pet no longer exists.");
                tracked.IsInShop = !_pet.IsInShop;
                tracked.ShopStatusOverrideAt = DateTime.Now;
                _context.SaveChanges();
                _pet.IsInShop = tracked.IsInShop;
                _pet.ShopStatusOverrideAt = tracked.ShopStatusOverrideAt;
                PetShopStatusNotifier.NotifyStatusChanged(_pet.PetId);
                InShopDetailTag.Visibility = tracked.IsInShop ? Visibility.Visible : Visibility.Collapsed;
                UpdateShopStatusButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update shop status: {ex.Message}", "Pet Status Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
