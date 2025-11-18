using System.Text.RegularExpressions;
using System.Windows;
using indiv_wpf.Data;
using indiv_wpf.Models;
using Microsoft.EntityFrameworkCore;

namespace indiv_wpf.Pages
{
    public partial class UserFormWindow : Window
    {
        private readonly int? _userId;
        private User? _user;

        public UserFormWindow(int? userId = null)
        {
            InitializeComponent();
            _userId = userId;
            LoadData();
            LoadUser();
        }

        private void LoadData()
        {
            using var context = new AppDbContext();

            // Charger les sites
            var sites = context.Sites.ToList();
            cmbSite.ItemsSource = sites;

            // Charger les services
            var services = context.Services.ToList();
            cmbService.ItemsSource = services;
        }

        private void LoadUser()
        {
            if (_userId.HasValue)
            {
                using var context = new AppDbContext();
                _user = context.Users
                    .Include(u => u.Site)
                    .Include(u => u.Service)
                    .FirstOrDefault(u => u.Id == _userId.Value);

                if (_user != null)
                {
                    txtTitle.Text = "Modifier Salarié";
                    txtNom.Text = _user.Nom;
                    txtPrenom.Text = _user.Prenom;
                    txtEmail.Text = _user.Email;
                    txtTelFixe.Text = _user.TelephoneFixe;
                    txtTelPortable.Text = _user.TelephonePortable;
                    txtPassword.Password = _user.Password;
                    cmbSite.SelectedValue = _user.SiteId;
                    cmbService.SelectedValue = _user.ServiceId;
                    btnSupprimer.Visibility = Visibility.Visible;
                }
            }
            else
            {
                txtTitle.Text = "Nouveau Salarié";
                btnSupprimer.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtTelPortable.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Password) ||
                cmbSite.SelectedValue == null ||
                cmbService.SelectedValue == null)
            {
                MessageBox.Show("Veuillez renseigner tous les champs obligatoires.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Validation email
            var emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.(com|fr|net|org)$";
            if (!Regex.IsMatch(txtEmail.Text, emailPattern))
            {
                MessageBox.Show("Adresse email invalide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using var context = new AppDbContext();

            if (_userId.HasValue)
            {
                // Modification
                var user = context.Users.Find(_userId.Value);
                if (user != null)
                {
                    user.Nom = txtNom.Text;
                    user.Prenom = txtPrenom.Text;
                    user.Email = txtEmail.Text;
                    user.TelephoneFixe = txtTelFixe.Text;
                    user.TelephonePortable = txtTelPortable.Text;
                    user.Password = txtPassword.Password;
                    user.SiteId = (int)cmbSite.SelectedValue;
                    user.ServiceId = (int)cmbService.SelectedValue;
                }
            }
            else
            {
                // Création
                var newUser = new User
                {
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Email = txtEmail.Text,
                    TelephoneFixe = txtTelFixe.Text,
                    TelephonePortable = txtTelPortable.Text,
                    Password = txtPassword.Password,
                    SiteId = (int)cmbSite.SelectedValue,
                    ServiceId = (int)cmbService.SelectedValue
                };
                context.Users.Add(newUser);
            }

            context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Voulez-vous vraiment supprimer cet élément ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes && _userId.HasValue)
            {
                using var context = new AppDbContext();
                var user = context.Users.Find(_userId.Value);
                if (user != null)
                {
                    context.Users.Remove(user);
                    context.SaveChanges();
                    DialogResult = true;
                    Close();
                }
            }
        }
    }
}
