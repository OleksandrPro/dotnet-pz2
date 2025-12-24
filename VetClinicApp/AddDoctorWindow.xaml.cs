using System.Windows;
using VetClinicApp.Models;

namespace VetClinicApp
{
    public partial class AddDoctorWindow : Window
    {
        private readonly VetClinicContext _context;

        public AddDoctorWindow()
        {
            InitializeComponent();
            _context = new VetClinicContext();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) ||
                string.IsNullOrWhiteSpace(TxtSpecialization.Text))
            {
                MessageBox.Show("Заповніть усі поля");
                return;
            }

            var doctor = new Doctor
            {
                FullName = TxtFullName.Text.Trim(),
                Specialization = TxtSpecialization.Text.Trim()
            };

            _context.Doctors.Add(doctor);
            _context.SaveChanges();

            DialogResult = true;
            Close();
        }
    }
}

