using System.Windows;
using System.Windows.Controls;
using indiv_wpf.Data;
using indiv_wpf.Models;
using indiv_wpf.Services;
using Microsoft.EntityFrameworkCore;

namespace indiv_wpf.Pages
{
    public partial class UserDetailPage : Page
    {
        private readonly MainWindow _mainWindow;
        private readonly int _userId;
        private User? _user;

        public UserDetailPage(MainWindow mainWindow, int userId)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _userId = userId;
            LoadUser();
            UpdateButtonsVisibility();
        }

        private void LoadUser()
        {
            using var context = new AppDbContext();
            _user = context.Users
                .Include(u => u.Site)
                .Include(u => u.Service)
                .FirstOrDefault(u => u.Id == _userId);

            if (_user != null)
            {
                txtNom.Text = _user.Nom;
                txtPrenom.Text = _user.Prenom;
                txtTelFixe.Text = _user.TelephoneFixe;
                txtTelPortable.Text = _user.TelephonePortable;
                txtEmail.Text = _user.Email;
                txtService.Text = _user.Service?.Nom ?? "N/A";
                txtSite.Text = _user.Site?.Nom ?? "N/A";
            }
        }

        private void UpdateButtonsVisibility()
        {
            panelButtons.Visibility = AuthService.IsAuthenticated ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (_user != null)
            {
                var formWindow = new UserFormWindow(_user.Id);
                if (formWindow.ShowDialog() == true)
                {
                    // Recharger les données après modification
                    LoadUser();
                }
            }
        }

        private void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Voulez-vous vraiment supprimer cet élément ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using var context = new AppDbContext();
                var user = context.Users.Find(_userId);
                if (user != null)
                {
                    context.Users.Remove(user);
                    context.SaveChanges();
                    _mainWindow.NavigateToPage(new UsersCrudPage(_mainWindow));
                }
            }
        }
    }
}
