using System.Windows;
using indiv_wpf.Data;

namespace indiv_wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Initialiser la base de données
            using var context = new AppDbContext();
            DbSeeder.SeedIfEmpty(context);
        }
    }

}
