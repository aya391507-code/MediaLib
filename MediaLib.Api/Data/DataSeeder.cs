using MediaLib.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<Utilisateur>>();

        await db.Database.MigrateAsync();

        // Rôles et un compte de test par rôle
        foreach (var role in new[] { "Membre", "Bibliothecaire", "Admin" })
        {
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

            var email = $"{role.ToLower()}@medialib.tn";
            if (await users.FindByEmailAsync(email) is null)
            {
                var user = new Utilisateur
                {
                    UserName = email,
                    Email = email,
                    Nom = "Test",
                    Prenom = role
                };
                var result = await users.CreateAsync(user, "Test1234!");
                if (result.Succeeded)
                    await users.AddToRoleAsync(user, role);
            }
        }

        if (await db.Livres.AnyAsync()) return;

        var roman = new Categorie { Libelle = "Roman" };
        var sf = new Categorie { Libelle = "Science-fiction" };
        var policier = new Categorie { Libelle = "Policier" };
        var aventure = new Categorie { Libelle = "Aventure" };
        var essai = new Categorie { Libelle = "Essai et témoignage" };

        var numero = 0;

        void Ajouter(string prenom, string nom,
                     params (string Titre, int Annee, Categorie Cat)[] livres)
        {
            var auteur = new Auteur
            {
                Prenom = prenom,
                Nom = nom,
                Biographie = $"Biographie de {prenom} {nom}."
            };

            foreach (var (titre, annee, cat) in livres)
            {
                db.Livres.Add(new Livre
                {
                    Titre = titre,
                    AnneePublication = annee,
                    Categorie = cat,
                    Auteur = auteur,
                    ISBN = CreerIsbn(++numero),
                    Resume = $"{titre}, de {prenom} {nom}.",
                    NombreExemplaires = 3,
                    NombreDisponibles = 3
                });
            }
        }

        Ajouter("Victor", "Hugo", ("Les Misérables", 1862, roman),
            ("Notre-Dame de Paris", 1831, roman), ("Le Dernier Jour d'un condamné", 1829, roman));
        Ajouter("Albert", "Camus", ("L'Étranger", 1942, roman),
            ("La Peste", 1947, roman), ("La Chute", 1956, roman));
        Ajouter("Jules", "Verne", ("Vingt mille lieues sous les mers", 1870, aventure),
            ("Le Tour du monde en quatre-vingts jours", 1872, aventure),
            ("Voyage au centre de la Terre", 1864, aventure));
        Ajouter("Alexandre", "Dumas", ("Les Trois Mousquetaires", 1844, aventure),
            ("Le Comte de Monte-Cristo", 1844, aventure), ("La Reine Margot", 1845, roman));
        Ajouter("George", "Orwell", ("1984", 1949, sf),
            ("La Ferme des animaux", 1945, roman), ("Hommage à la Catalogne", 1938, essai));
        Ajouter("Agatha", "Christie", ("Le Crime de l'Orient-Express", 1934, policier),
            ("Mort sur le Nil", 1937, policier), ("Ils étaient dix", 1939, policier));
        Ajouter("Isaac", "Asimov", ("Fondation", 1951, sf),
            ("Fondation et Empire", 1952, sf), ("Les Robots", 1950, sf));
        Ajouter("Naguib", "Mahfouz", ("Impasse des deux palais", 1956, roman),
            ("Le Palais du désir", 1957, roman), ("Le Jardin du passé", 1957, roman));
        Ajouter("Tahar", "Ben Jelloun", ("L'Enfant de sable", 1985, roman),
            ("La Nuit sacrée", 1987, roman), ("Le Racisme expliqué à ma fille", 1998, essai));
        Ajouter("Antoine", "de Saint-Exupéry", ("Le Petit Prince", 1943, roman),
            ("Vol de nuit", 1931, roman), ("Terre des hommes", 1939, essai));

        await db.SaveChangesAsync();
    }

    // ISBN-13 fictif mais avec une clé de contrôle correcte
    private static string CreerIsbn(int numero)
    {
        var debut = $"978000000{numero:D3}";
        var somme = debut.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum();
        return debut + (10 - somme % 10) % 10;
    }
}