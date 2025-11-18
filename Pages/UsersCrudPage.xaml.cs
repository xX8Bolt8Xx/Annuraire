using System.Windows.Controls;
using System.Windows.Input;
using indiv_wpf.Data;
using indiv_wpf.Models;
using Microsoft.EntityFrameworkCore;

namespace indiv_wpf.Pages
{
    public partial class UsersCrudPage : Page
    {
        private readonly MainWindow _mainWindow;

        public UsersCrudPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            LoadUsers();
        }

        private void LoadUsers()
        {
            using var context = new AppDbContext();
            var users = context.Users
                .Include(u => u.Site)
                .Include(u => u.Service)
                .ToList();
            dgUsers.ItemsSource = users;
        }

        private void BtnCreer_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var formWindow = new UserFormWindow();
            if (formWindow.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        private void DgUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                var formWindow = new UserFormWindow(selectedUser.Id);
                if (formWindow.ShowDialog() == true)
                {
                    LoadUsers();
                }
            }
        }
    }
}
