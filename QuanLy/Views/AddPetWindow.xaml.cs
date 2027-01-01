using System.Windows;
using System.Windows.Controls;
using QuanLy.Models;
using QuanLy.ViewModels;
using System.Windows.Controls;

namespace QuanLy.Views
{
    public partial class AddPetWindow : Window
    {
        private readonly AppointmentDetailViewModel _vm;

        public AddPetWindow(AppointmentDetailViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            var types = vm.GetPetTypes();
            TypeBox.ItemsSource = types;
            var wanted = vm.RequestedPetType;
            if (!string.IsNullOrWhiteSpace(wanted))
            {
                var match = types.FirstOrDefault(t =>
                    t.TypeName.Equals(wanted, StringComparison.OrdinalIgnoreCase));
                TypeBox.SelectedItem = match ?? types.FirstOrDefault(t => t.TypeName == "Other");
                if (match == null) OtherBox.Text = wanted;
            }
            NameBox.Text = vm.RequestedPetName ?? "";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || TypeBox.SelectedItem is not PetType type)
            {
                MessageBox.Show("Vui lòng nhập tên và chọn loại.");
                return;
            }

            if (type.TypeName == "Other" && string.IsNullOrWhiteSpace(OtherBox.Text))
            {
                MessageBox.Show("Vui lòng nhập đó là con gì.");
                return;
            }

            double? weight = null;
            if (!string.IsNullOrWhiteSpace(WeightBox.Text))
            {
                if (!double.TryParse(WeightBox.Text, out var w) || w <= 0)
                {
                    MessageBox.Show("Cân nặng không hợp lệ.");
                    return;
                }
                weight = w;
            }

            try
            {
                _vm.AddPet(new Pet
                {
                    PetName = NameBox.Text.Trim(),
                    PetTypeId = type.TypeName == "Other"
                        ? _vm.GetOrAddPetType(OtherBox.Text.Trim())
                        : type.PetTypeId,
                    Breed = BreedBox.Text.Trim(),
                    Gender = GenderBox.Text.Trim(),
                    DateOfBirth = BirthBox.SelectedDate,
                    Weight = weight,
                    Notes = NotesBox.Text.Trim()
                });
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thêm được pet: {ex.Message}");
            }
        }
        private void TypeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OtherPanel.Visibility = TypeBox.SelectedItem is PetType t && t.TypeName == "Other"
                ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
