using System.Windows;
using System.Windows.Input;
using indiv_wpf.Pages;
using indiv_wpf.Services;

namespace indiv_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Naviguer vers la page d'accueil au démarrage
            MainFrame.Navigate(new HomePage(this));

            // Mettre à jour le bouton d'authentification
            UpdateAuthButton();

            // Gérer le raccourci clavier Ctrl+Shift+L
            this.PreviewKeyDown += MainWindow_PreviewKeyDown;
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Vérifier Ctrl + Shift + L
            if (e.Key == Key.L &&
                Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
            {
                NavigateToLogin();
                e.Handled = true;
            }
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new HomePage(this));
        }

        private void BtnSites_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.IsAuthenticated)
            {
                MainFrame.Navigate(new SitesCrudPage(this));
            }
            else
            {
                MainFrame.Navigate(new LoginPage(this));
            }
        }

        private void BtnServices_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.IsAuthenticated)
            {
                MainFrame.Navigate(new ServicesCrudPage(this));
            }
            else
            {
                MainFrame.Navigate(new LoginPage(this));
            }
        }

        private void BtnSalaries_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.IsAuthenticated)
            {
                MainFrame.Navigate(new UsersCrudPage(this));
            }
            else
            {
                MainFrame.Navigate(new LoginPage(this));
            }
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.IsAuthenticated)
            {
                // Déconnexion
                AuthService.Logout();
                UpdateAuthButton();
                MainFrame.Navigate(new HomePage(this));
            }
            else
            {
                // Connexion
                NavigateToLogin();
            }
        }

        private void NavigateToLogin()
        {
            MainFrame.Navigate(new LoginPage(this));
        }

        public void UpdateAuthButton()
        {
            btnAuth.Content = AuthService.IsAuthenticated ? "Se déconnecter" : "Connexion";
        }

        public void NavigateToPage(object page)
        {
            MainFrame.Navigate(page);
        }
    }
}