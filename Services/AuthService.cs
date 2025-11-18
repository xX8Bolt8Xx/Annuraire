using indiv_wpf.Data;
using Microsoft.EntityFrameworkCore;

namespace indiv_wpf.Services
{
    public static class AuthService
    {
        public static bool IsAuthenticated { get; private set; }
        public static string? CurrentUserName { get; private set; }

        public static bool Login(string username, string password)
        {
            using var context = new AppDbContext();
            var user = context.Users
                .FirstOrDefault(u => u.Email == username && u.Password == password);

            if (user != null)
            {
                IsAuthenticated = true;
                CurrentUserName = $"{user.Prenom} {user.Nom}";
                return true;
            }

            return false;
        }

        public static void Logout()
        {
            IsAuthenticated = false;
            CurrentUserName = null;
        }
    }
}
