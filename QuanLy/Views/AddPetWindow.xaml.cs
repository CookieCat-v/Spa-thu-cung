using System.Windows;
using QuanLy.Models;
using QuanLy.ViewModels;

namespace QuanLy.Views
{
    public partial class AddPetWindow : Window
    {
        private readonly AppointmentDetailViewModel _vm;

        public AddPetWindow(AppointmentDetailViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            TypeBox.ItemsSource = vm.GetPetTypes();
            NameBox.Text = vm.RequestedPetName ?? "";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || TypeBox.SelectedItem is not PetType type)
            {
                MessageBox.Show("Vui lòng nhập tên và chọn loại.");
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
                    PetTypeId = type.PetTypeId,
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
    }
}
