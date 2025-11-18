using indiv_wpf.Models;

namespace indiv_wpf.Data
{
    public static class DbSeeder
    {
        private static readonly string[] Noms = new[]
        {
            "Martin", "Bernard", "Dubois", "Thomas", "Robert", "Richard", "Petit", "Durand", "Leroy", "Moreau",
            "Simon", "Laurent", "Lefebvre", "Michel", "Garcia", "David", "Bertrand", "Roux", "Vincent", "Fournier",
            "Morel", "Girard", "Andre", "Lefevre", "Mercier", "Dupont", "Lambert", "Bonnet", "Francois", "Martinez",
            "Legrand", "Garnier", "Faure", "Rousseau", "Blanc", "Guerin", "Muller", "Henry", "Roussel", "Nicolas",
            "Perrin", "Morin", "Mathieu", "Clement", "Gauthier", "Dumont", "Lopez", "Fontaine", "Chevalier", "Robin"
        };

        private static readonly string[] Prenoms = new[]
        {
            "Jean", "Marie", "Pierre", "Michel", "André", "Philippe", "Alain", "Jacques", "Bernard", "Paul",
            "Sophie", "Julie", "Emma", "Léa", "Chloé", "Camille", "Sarah", "Laura", "Manon", "Lucie",
            "Lucas", "Hugo", "Théo", "Louis", "Gabriel", "Arthur", "Jules", "Raphaël", "Adam", "Alexandre",
            "Nathalie", "Isabelle", "Sylvie", "Catherine", "Françoise", "Martine", "Christine", "Monique", "Annie", "Jacqueline",
            "Nicolas", "Julien", "Antoine", "Maxime", "Thomas", "Sébastien", "Vincent", "François", "Laurent", "David"
        };

        public static void SeedIfEmpty(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Sites.Any())
            {
                return; // La base de données a déjà été initialisée
            }

            // Ajouter les sites
            var sites = new List<Site>
            {
                new Site { Nom = "Paris" },
                new Site { Nom = "Lyon" },
                new Site { Nom = "Lille" },
                new Site { Nom = "Marseille" },
                new Site { Nom = "Toulouse" },
                new Site { Nom = "Nice" },
                new Site { Nom = "Nantes" },
                new Site { Nom = "Bordeaux" },
                new Site { Nom = "Strasbourg" },
                new Site { Nom = "Montpellier" }
            };

            context.Sites.AddRange(sites);
            context.SaveChanges();

            // Ajouter les services
            var services = new List<Service>
            {
                new Service { Nom = "Informatique" },
                new Service { Nom = "RH" },
                new Service { Nom = "Support" },
                new Service { Nom = "Comptabilité" },
                new Service { Nom = "Marketing" },
                new Service { Nom = "Ventes" },
                new Service { Nom = "Développement" },
                new Service { Nom = "Direction" }
            };

            context.Services.AddRange(services);
            context.SaveChanges();

            // Générer 1000 utilisateurs
            var users = new List<User>();
            var random = new Random(42); // Seed fixe pour avoir les mêmes données à chaque fois

            // Ajouter l'admin
            users.Add(new User
            {
                Nom = "admin",
                Prenom = "admin",
                Email = "admin@exemple.com",
                Password = "admin123",
                TelephoneFixe = GeneratePhoneFixe(random),
                TelephonePortable = GeneratePhonePortable(random),
                SiteId = sites[0].Id,
                ServiceId = services[0].Id
            });

            // Générer 999 utilisateurs supplémentaires
            for (int i = 1; i < 1000; i++)
            {
                var nom = Noms[random.Next(Noms.Length)];
                var prenom = Prenoms[random.Next(Prenoms.Length)];
                var email = $"{prenom.ToLower()}.{nom.ToLower()}{i}@exemple.com";
                var siteId = sites[random.Next(sites.Count)].Id;
                var serviceId = services[random.Next(services.Count)].Id;

                users.Add(new User
                {
                    Nom = nom,
                    Prenom = prenom,
                    Email = email,
                    Password = "password123",
                    TelephoneFixe = GeneratePhoneFixe(random),
                    TelephonePortable = GeneratePhonePortable(random),
                    SiteId = siteId,
                    ServiceId = serviceId
                });
            }

            context.Users.AddRange(users);
            context.SaveChanges();
        }

        private static string GeneratePhoneFixe(Random random)
        {
            // Format: 01 XX XX XX XX
            return $"01{random.Next(10, 99)}{random.Next(10, 99)}{random.Next(10, 99)}{random.Next(10, 99)}";
        }

        private static string GeneratePhonePortable(Random random)
        {
            // Format: 06 XX XX XX XX ou 07 XX XX XX XX
            var prefix = random.Next(2) == 0 ? "06" : "07";
            return $"{prefix}{random.Next(10, 99)}{random.Next(10, 99)}{random.Next(10, 99)}{random.Next(10, 99)}";
        }
    }
}
