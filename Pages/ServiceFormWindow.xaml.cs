using System.Windows;
using indiv_wpf.Data;
using indiv_wpf.Models;

namespace indiv_wpf.Pages
{
    public partial class ServiceFormWindow : Window
    {
        private readonly int? _serviceId;
        private Service? _service;

        public ServiceFormWindow(int? serviceId = null)
        {
            InitializeComponent();
            _serviceId = serviceId;
            LoadService();
        }

        private void LoadService()
        {
            if (_serviceId.HasValue)
            {
                using var context = new AppDbContext();
                _service = context.Services.Find(_serviceId.Value);

                if (_service != null)
                {
                    txtTitle.Text = "Modifier Service";
                    txtNom.Text = _service.Nom;
                    btnSupprimer.Visibility = Visibility.Visible;
                }
            }
            else
            {
                txtTitle.Text = "Nouveau Service";
                btnSupprimer.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Veuillez renseigner tous les champs obligatoires.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using var context = new AppDbContext();

            if (_serviceId.HasValue)
            {
                // Modification
                var service = context.Services.Find(_serviceId.Value);
                if (service != null)
                {
                    service.Nom = txtNom.Text;
                }
            }
            else
            {
                // Création
                var newService = new Service
                {
                    Nom = txtNom.Text
                };
                context.Services.Add(newService);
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

            if (result == MessageBoxResult.Yes && _serviceId.HasValue)
            {
                using var context = new AppDbContext();
                var service = context.Services.Find(_serviceId.Value);
                if (service != null)
                {
                    context.Services.Remove(service);
                    context.SaveChanges();
                    DialogResult = true;
                    Close();
                }
            }
        }
    }
}
