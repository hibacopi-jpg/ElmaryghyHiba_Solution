using ElmaryghyHiba_MVC.Entities;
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
        }

        private static async Task AjouterCatalogueAsync(GymDbContext context)
        {
            if (await context.TypesAbonnement.AnyAsync() || await context.Activites.AnyAsync())
            {
                return;
            }

            var musculation = new Activite { Nom = "Musculation", Description = "Machines et poids libres" };
            var cardio = new Activite { Nom = "Cardio", Description = "Tapis, vélos et rameurs" };
            var fitness = new Activite { Nom = "Fitness", Description = "Exercices en salle" };

            context.TypesAbonnement.AddRange(
                CreerType("Mensuel", 1, 250m, musculation),
                CreerType("Trimestriel", 3, 650m, musculation, cardio),
                CreerType("Semestriel", 6, 1200m, musculation, cardio, fitness),
                CreerType("Annuel", 12, 2200m, musculation, cardio, fitness));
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
