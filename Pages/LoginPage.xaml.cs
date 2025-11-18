using System.Windows;
using System.Windows.Controls;
using indiv_wpf.Services;

namespace indiv_wpf.Pages
{
    public partial class LoginPage : Page
    {
        private readonly MainWindow _mainWindow;

        public LoginPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            // Donner le focus au champ Identifiant
            Loaded += (s, e) => txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var username = txtUsername.Text;
            var password = txtPassword.Password;

            if (AuthService.Login(username, password))
            {
                _mainWindow.UpdateAuthButton();
                _mainWindow.NavigateToPage(new HomePage(_mainWindow));
            }
            else
            {
                MessageBox.Show("Identifiants invalides.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
