using System.Windows;
using indiv_wpf.Data;
using indiv_wpf.Models;

namespace indiv_wpf.Pages
{
    public partial class SiteFormWindow : Window
    {
        private readonly int? _siteId;
        private Site? _site;

        public SiteFormWindow(int? siteId = null)
        {
            InitializeComponent();
            _siteId = siteId;
            LoadSite();
        }

        private void LoadSite()
        {
            if (_siteId.HasValue)
            {
                using var context = new AppDbContext();
                _site = context.Sites.Find(_siteId.Value);

                if (_site != null)
                {
                    txtTitle.Text = "Modifier Site";
                    txtNom.Text = _site.Nom;
                    btnSupprimer.Visibility = Visibility.Visible;
                }
            }
            else
            {
                txtTitle.Text = "Nouveau Site";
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

            if (_siteId.HasValue)
            {
                // Modification
                var site = context.Sites.Find(_siteId.Value);
                if (site != null)
                {
                    site.Nom = txtNom.Text;
                }
            }
            else
            {
                // Création
                var newSite = new Site
                {
                    Nom = txtNom.Text
                };
                context.Sites.Add(newSite);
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

            if (result == MessageBoxResult.Yes && _siteId.HasValue)
            {
                using var context = new AppDbContext();
                var site = context.Sites.Find(_siteId.Value);
                if (site != null)
                {
                    context.Sites.Remove(site);
                    context.SaveChanges();
                    DialogResult = true;
                    Close();
                }
            }
        }
    }
}
