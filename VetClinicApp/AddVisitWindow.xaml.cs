using System;
using System.Linq;
using System.Windows;
using VetClinicApp.Models;

namespace VetClinicApp
{
    public partial class AddVisitWindow : Window
    {
        private readonly VetClinicContext _context;

        public AddVisitWindow()
        {
            InitializeComponent();
            _context = new VetClinicContext();

            CmbAnimal.ItemsSource = _context.Animals.ToList();
            CmbDoctor.ItemsSource = _context.Doctors.ToList();
            DpVisitDate.SelectedDate = DateTime.Now;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbAnimal.SelectedItem == null ||
                CmbDoctor.SelectedItem == null ||
                !DpVisitDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Заповніть усі поля");
                return;
            }

            decimal price;
            if (!decimal.TryParse(TxtPrice.Text, out price))
            {
                MessageBox.Show("Вартість має бути числом");
                return;
            }

            var visit = new Visit
            {
                AnimalId = ((Animal)CmbAnimal.SelectedItem).Id,
                DoctorId = ((Doctor)CmbDoctor.SelectedItem).Id,
                VisitDate = DpVisitDate.SelectedDate.Value,
                Price = price
            };

            _context.Visits.Add(visit);
            _context.SaveChanges();

            DialogResult = true;
            Close();
        }
    }
}

