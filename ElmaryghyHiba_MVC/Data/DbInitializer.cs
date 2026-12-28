using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Data
{
    /// <summary>
    /// Données de départ. Chaque partie n'est ajoutée que si elle n'existe pas encore :
    /// relancer l'application ne modifie donc jamais les données déjà saisies.
    /// </summary>
    public static class DbInitializer
    {
        public static async Task InitialiserAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<GymDbContext>();

            // Équivalent de Update-Database : applique les migrations manquantes
            await context.Database.MigrateAsync();

            await AjouterCatalogueAsync(context);
            await AjouterReglagesAsync(context);
            await AjouterRolesEtGerantAsync(services); // avant la démonstration, qui utilise les rôles
        }

        // Le compte gérant est lu dans appsettings.Development.json (section CompteGerant)
        private static async Task AjouterRolesEtGerantAsync(IServiceProvider services)
        {
            var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { Roles.Gerant, Roles.Adherent })
            {
                if (!await roles.RoleExistsAsync(role))
                {
                    await roles.CreateAsync(new IdentityRole(role));
                }
            }

            var configuration = services.GetRequiredService<IConfiguration>();
            var utilisateurs = services.GetRequiredService<UserManager<Utilisateur>>();
            var email = configuration["CompteGerant:Email"];
            var motDePasse = configuration["CompteGerant:MotDePasse"];
            if (email == null || motDePasse == null || await utilisateurs.FindByNameAsync(email) != null)
            {
                return;
            }

            var gerant = new Utilisateur { UserName = email, Email = email, EmailConfirmed = true };
            var resultat = await utilisateurs.CreateAsync(gerant, motDePasse);
            if (!resultat.Succeeded)
            {
                throw new InvalidOperationException("Création du compte gérant impossible : "
                    + string.Join(" ", resultat.Errors.Select(e => e.Description)));
            }
            await utilisateurs.AddToRoleAsync(gerant, Roles.Gerant);
        }

        // Réglages de ZONE 7 : ajoutés une seule fois, ensuite le gérant les change dans Paramètres
        private static async Task AjouterReglagesAsync(GymDbContext context)
        {
            if (await context.ParametresSalle.AnyAsync())
            {
                return;
            }

            context.ParametresSalle.Add(new ParametresSalle
            {
                Telephone = "0684062421",
                Adresse = "Bd Al Qods, Aïn Chock, Casablanca",
                TarifTaekwondo = 150m,
                TarifInscription = 150m
            });
            for (var jour = 0; jour < 7; jour++)
            {
                context.Horaires.Add(new HoraireJour
                {
                    Jour = jour,
                    // Lundi, mercredi, vendredi : femmes. Mardi, jeudi, samedi : hommes. Dimanche : fermé.
                    Public = jour == 0 ? PublicJour.Ferme : jour % 2 == 1 ? PublicJour.Femmes : PublicJour.Hommes,
                    Ouvre = 7,
                    Ferme = 24
                });
            }

            if (!await context.Activites.AnyAsync(a => a.Nom == "Taekwondo"))
            {
                context.Activites.Add(new Activite { Nom = "Taekwondo", Description = "Deux cours du soir par semaine" });
            }

            // Une base créée avant ZONE 7 contient d'anciens prix d'exemple. On les remplace par ceux de la salle,
            // seulement s'ils n'ont jamais été changés et si aucun abonnement n'existe.
            if (!await context.Abonnements.AnyAsync())
            {
                var prix = new Dictionary<(string, decimal), decimal>
                {
                    [("Mensuel", 250m)] = 200m,
                    [("Trimestriel", 650m)] = 600m,
                    [("Annuel", 2200m)] = 2400m
                };
                foreach (var type in await context.TypesAbonnement.ToListAsync())
                {
                    if (prix.TryGetValue((type.Libelle, type.PrixDefaut), out var nouveau))
                    {
                        type.PrixDefaut = nouveau;
                    }
                }
            }

            await context.SaveChangesAsync();
        }

        private static async Task AjouterCatalogueAsync(GymDbContext context)
        {
            if (await context.TypesAbonnement.AnyAsync() || await context.Activites.AnyAsync())
            {
                return;
            }

            var musculation = new Activite { Nom = "Musculation", Description = "Barres, haltères, bancs et machines" };
            var cardio = new Activite { Nom = "Cardio", Description = "Sur tapis, avec un coach" };

            context.TypesAbonnement.AddRange(
                CreerType("Mensuel", 1, 200m, musculation, cardio),
                CreerType("Trimestriel", 3, 600m, musculation, cardio),
                CreerType("Semestriel", 6, 1200m, musculation, cardio),
                CreerType("Annuel", 12, 2400m, musculation, cardio));
            await context.SaveChangesAsync();
        }

        private static TypeAbonnement CreerType(string libelle, int mois, decimal prix, params Activite[] activites) =>
            new()
            {
                Libelle = libelle,
                DureeMois = mois,
                PrixDefaut = prix,
                Activites = activites.Select(a => new TypeAbonnementActivite { Activite = a }).ToList()
            };
    }
}
