using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using indiv_wpf.Data;
using indiv_wpf.Models;
using Microsoft.EntityFrameworkCore;

namespace indiv_wpf.Pages
{
    public partial class HomePage : Page
    {
        private readonly MainWindow _mainWindow;
        private List<User> _allUsers = new();
        private List<Site> _allSites = new();
        private List<Service> _allServices = new();

        public HomePage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            LoadData();
        }

        private void LoadData()
        {
            using var context = new AppDbContext();

            // Charger tous les utilisateurs avec leurs relations
            _allUsers = context.Users
                .Include(u => u.Site)
                .Include(u => u.Service)
                .ToList();

            // Charger tous les sites
            _allSites = context.Sites.ToList();

            // Charger tous les services
            _allServices = context.Services.ToList();

            // Remplir les ComboBox
            cmbSite.Items.Add("Tous");
            foreach (var site in _allSites)
            {
                cmbSite.Items.Add(site.Nom);
            }
            cmbSite.SelectedIndex = 0;

            cmbService.Items.Add("Tous");
            foreach (var service in _allServices)
            {
                cmbService.Items.Add(service.Nom);
            }
            cmbService.SelectedIndex = 0;

            // Afficher tous les utilisateurs au départ
            dgUsers.ItemsSource = _allUsers;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            var filteredUsers = _allUsers.AsEnumerable();

            // Filtre par nom
            if (!string.IsNullOrWhiteSpace(txtSearchName.Text))
            {
                var searchText = txtSearchName.Text.ToLower();
                filteredUsers = filteredUsers.Where(u =>
                    u.Nom.ToLower().Contains(searchText) ||
                    u.Prenom.ToLower().Contains(searchText));
            }

            // Filtre par site
            if (cmbSite.SelectedIndex > 0)
            {
                var selectedSiteName = cmbSite.SelectedItem.ToString();
                filteredUsers = filteredUsers.Where(u => u.Site?.Nom == selectedSiteName);
            }

            // Filtre par service
            if (cmbService.SelectedIndex > 0)
            {
                var selectedServiceName = cmbService.SelectedItem.ToString();
                filteredUsers = filteredUsers.Where(u => u.Service?.Nom == selectedServiceName);
            }

            dgUsers.ItemsSource = filteredUsers.ToList();
        }

        private void DgUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                _mainWindow.NavigateToPage(new UserDetailPage(_mainWindow, selectedUser.Id));
            }
        }
    }
}
