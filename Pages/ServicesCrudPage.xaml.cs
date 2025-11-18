using System.Windows.Controls;
using System.Windows.Input;
using indiv_wpf.Data;
using indiv_wpf.Models;

namespace indiv_wpf.Pages
{
    public partial class ServicesCrudPage : Page
    {
        private readonly MainWindow _mainWindow;

        public ServicesCrudPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            LoadServices();
        }

        private void LoadServices()
        {
            using var context = new AppDbContext();
            var services = context.Services.ToList();
            dgServices.ItemsSource = services;
        }

        private void BtnCreer_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var formWindow = new ServiceFormWindow();
            if (formWindow.ShowDialog() == true)
            {
                LoadServices();
            }
        }

        private void DgServices_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgServices.SelectedItem is Service selectedService)
            {
                var formWindow = new ServiceFormWindow(selectedService.Id);
                if (formWindow.ShowDialog() == true)
                {
                    LoadServices();
                }
            }
        }
    }
}
