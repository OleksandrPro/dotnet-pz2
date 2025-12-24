using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using VetClinicApp.Models;

namespace VetClinicApp
{
    public partial class MainWindow : Window
    {
        private readonly VetClinicContext _context;
        private int _currentPage = 1;
        private int _pageSize = 10;

        public MainWindow()
        {
            InitializeComponent();
            _context = new VetClinicContext();
            _context.Database.Initialize(false);

            LoadAnimals();
            LoadDoctors();
            LoadVisits();
        }

        private void LoadAnimals()
        {
            AnimalComboBox.ItemsSource = _context.Animals.OrderBy(a => a.Name).ToList();
            AnimalComboBox.SelectedIndex = -1;
        }

        private void LoadDoctors()
        {
            DoctorComboBox.ItemsSource = _context.Doctors.OrderBy(d => d.FullName).ToList();
            DoctorComboBox.SelectedIndex = -1;
        }

        private void LoadVisits(string search = "", int page = 1)
        {
            var query = _context.Visits
                .Include(v => v.Animal)
                .Include(v => v.Doctor)
                .AsQueryable();

            if (AnimalComboBox.SelectedItem is Animal animal)
                query = query.Where(v => v.AnimalId == animal.Id);

            if (DoctorComboBox.SelectedItem is Doctor doctor)
                query = query.Where(v => v.DoctorId == doctor.Id);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(v => v.Animal.Name.Contains(search));

            query = query.OrderByDescending(v => v.VisitDate);

            VisitsDataGrid.ItemsSource = query
                .Skip((page - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            _currentPage = 1;
            LoadVisits(TxtSearch.Text, _currentPage);
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _currentPage = 1;
            LoadVisits(TxtSearch.Text, _currentPage);
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            AnimalComboBox.SelectedIndex = -1;
            DoctorComboBox.SelectedIndex = -1;
            TxtSearch.Text = "";
            _currentPage = 1;
            LoadVisits();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (VisitsDataGrid.SelectedItem is Visit visit)
            {
                var dbVisit = _context.Visits.Find(visit.Id);
                if (dbVisit != null)
                {
                    _context.Visits.Remove(dbVisit);
                    _context.SaveChanges();
                    LoadVisits(TxtSearch.Text, _currentPage);
                }
            }
        }

        private void BtnNextPage_Click(object sender, RoutedEventArgs e)
        {
            _currentPage++;
            LoadVisits(TxtSearch.Text, _currentPage);
        }

        private void BtnPrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
                _currentPage--;

            LoadVisits(TxtSearch.Text, _currentPage);
        }
        private void BtnAddAnimal_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddAnimalWindow();
            if (window.ShowDialog() == true)
            {
                LoadAnimals();
            }
        }

        private void BtnAddDoctor_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddDoctorWindow();
            if (window.ShowDialog() == true)
            {
                LoadDoctors();
            }
        }

        private void BtnAddVisit_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddVisitWindow();
            if (window.ShowDialog() == true)
            {
                LoadVisits(TxtSearch.Text, _currentPage);
            }
        }

    }
}
