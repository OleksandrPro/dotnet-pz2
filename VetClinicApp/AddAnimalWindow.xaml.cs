using System.Windows;
using System.Xml.Linq;
using VetClinicApp.Models;

namespace VetClinicApp
{
    public partial class AddAnimalWindow : Window
    {
        private readonly VetClinicContext _context;

        public AddAnimalWindow()
        {
            InitializeComponent();
            _context = new VetClinicContext();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) ||
                string.IsNullOrWhiteSpace(TxtSpecies.Text))
            {
                MessageBox.Show("Заповніть усі поля");
                return;
            }

            int age;
            if (!int.TryParse(TxtAge.Text, out age))
            {
                MessageBox.Show("Вік має бути числом");
                return;
            }

            var animal = new Animal
            {
                Name = TxtName.Text.Trim(),
                Species = TxtSpecies.Text.Trim(),
                Age = age
            };

            _context.Animals.Add(animal);
            _context.SaveChanges();

            DialogResult = true;
            Close();
        }
    }
}

