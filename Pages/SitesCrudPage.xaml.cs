using System.Windows.Controls;
using System.Windows.Input;
using indiv_wpf.Data;
using indiv_wpf.Models;

namespace indiv_wpf.Pages
{
    public partial class SitesCrudPage : Page
    {
        private readonly MainWindow _mainWindow;

        public SitesCrudPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            LoadSites();
        }

        private void LoadSites()
        {
            using var context = new AppDbContext();
            var sites = context.Sites.ToList();
            dgSites.ItemsSource = sites;
        }

        private void BtnCreer_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var formWindow = new SiteFormWindow();
            if (formWindow.ShowDialog() == true)
            {
                LoadSites();
            }
        }

        private void DgSites_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgSites.SelectedItem is Site selectedSite)
            {
                var formWindow = new SiteFormWindow(selectedSite.Id);
                if (formWindow.ShowDialog() == true)
                {
                    LoadSites();
                }
            }
        }
    }
}
