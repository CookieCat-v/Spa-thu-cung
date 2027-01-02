using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using QuanLy.Models;

namespace QuanLy.Views
{
    public partial class PetEditorWindow : Window
    {
        public Pet Pet { get; }

        public PetEditorWindow(IEnumerable<Customer> customers, IEnumerable<PetType> petTypes, Pet? pet = null)
        {
            InitializeComponent();
            PreviewKeyDown += PetEditorWindow_PreviewKeyDown;
            Pet = pet is null
                ? new Pet()
                : new Pet
                {
                    PetId = pet.PetId,
                    CustomerId = pet.CustomerId,
                    PetTypeId = pet.PetTypeId,
                    PetName = pet.PetName,
                    Breed = pet.Breed,
                    Gender = pet.Gender,
                    DateOfBirth = pet.DateOfBirth,
                    Weight = pet.Weight,
                    Notes = pet.Notes,
                    ImagePath = pet.ImagePath,
                    IsInShop = pet.IsInShop
                };

            TitleText.Text = pet is null ? "Add Pet" : "Edit Pet";
            CustomerComboBox.ItemsSource = customers.ToList();
            PetTypeComboBox.ItemsSource = petTypes.ToList();
            CustomerComboBox.SelectedValuePath = nameof(Customer.CustomerId);
            PetTypeComboBox.SelectedValuePath = nameof(PetType.PetTypeId);
            CustomerComboBox.SelectedValue = Pet.CustomerId;
            PetTypeComboBox.SelectedValue = Pet.PetTypeId;
            PetNameTextBox.Text = Pet.PetName;
            BreedTextBox.Text = Pet.Breed ?? string.Empty;
            GenderComboBox.SelectedIndex = Pet.Gender switch
            {
                "Male" => 1,
                "Female" => 2,
                _ => 0
            };
            DateOfBirthPicker.SelectedDate = Pet.DateOfBirth;
            WeightTextBox.Text = Pet.Weight?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;
            NotesTextBox.Text = Pet.Notes ?? string.Empty;
            IsInShopCheckBox.IsChecked = Pet.IsInShop;
        }

        private void PetEditorWindow_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            KeyboardFormBehavior.HandleEnter(e,
                new Control[]
                {
                    PetNameTextBox, CustomerComboBox, PetTypeComboBox, BreedTextBox,
                    GenderComboBox, DateOfBirthPicker, WeightTextBox, NotesTextBox, IsInShopCheckBox
                },
                () => Save_Click(this, new RoutedEventArgs()));
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PetNameTextBox.Text))
            {
                ShowValidation("Please enter the pet's name.", PetNameTextBox);
                return;
            }

            if (CustomerComboBox.SelectedItem is not Customer customer)
            {
                MessageBox.Show("Please select an owner.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                CustomerComboBox.Focus();
                return;
            }

            if (PetTypeComboBox.SelectedItem is not PetType petType)
            {
                MessageBox.Show("Please select a pet type.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PetTypeComboBox.Focus();
                return;
            }

            double? weight = null;
            if (!string.IsNullOrWhiteSpace(WeightTextBox.Text))
            {
                if (!double.TryParse(WeightTextBox.Text, NumberStyles.Float,
                        CultureInfo.CurrentCulture, out var parsedWeight) || parsedWeight <= 0)
                {
                    ShowValidation("Weight must be a positive number.", WeightTextBox);
                    return;
                }
                weight = parsedWeight;
            }

            Pet.CustomerId = customer.CustomerId;
            Pet.PetTypeId = petType.PetTypeId;
            Pet.PetName = PetNameTextBox.Text.Trim();
            Pet.Breed = OptionalText(BreedTextBox.Text);
            Pet.Gender = (GenderComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() == "Not specified"
                ? null
                : (GenderComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            Pet.DateOfBirth = DateOfBirthPicker.SelectedDate;
            Pet.Weight = weight;
            Pet.Notes = OptionalText(NotesTextBox.Text);
            Pet.IsInShop = IsInShopCheckBox.IsChecked == true;
            DialogResult = true;
        }

        private static string? OptionalText(string value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static void ShowValidation(string message, Control control)
        {
            MessageBox.Show(message, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            control.Focus();
        }
    }
}
