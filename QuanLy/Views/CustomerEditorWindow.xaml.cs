using System.Windows;
using QuanLy.Models;

namespace QuanLy.Views
{
    public partial class CustomerEditorWindow : Window
    {
        public CustomerEditorWindow(Customer customer, bool isReadOnly = false)
        {
            InitializeComponent();
            TitleText.Text = isReadOnly ? "Customer Details" : "Edit Customer";
            FullNameTextBox.Text = customer.FullName;
            PhoneTextBox.Text = customer.Phone;
            EmailTextBox.Text = customer.Email ?? string.Empty;
            FullNameTextBox.IsReadOnly = isReadOnly;
            PhoneTextBox.IsReadOnly = isReadOnly;
            EmailTextBox.IsReadOnly = isReadOnly;
            SaveButton.Visibility = isReadOnly ? Visibility.Collapsed : Visibility.Visible;
        }

        public string CustomerName => FullNameTextBox.Text.Trim();
        public string Phone => PhoneTextBox.Text.Trim();
        public string? Email => string.IsNullOrWhiteSpace(EmailTextBox.Text)
            ? null
            : EmailTextBox.Text.Trim();

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CustomerName))
            {
                MessageBox.Show("Please enter the customer's name.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(Phone) || Phone.Length > 15)
            {
                MessageBox.Show("Enter a phone number containing 1 to 15 characters.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneTextBox.Focus();
                return;
            }

            DialogResult = true;
        }
    }
}
