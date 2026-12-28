using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    /// <summary>Petits outils partagés par les services et les contrôleurs.</summary>
    public static class Requetes
    {
        /// <summary>Recherche sans tenir compte des majuscules ni des accents : « berrada » trouve « Berradà ».</summary>
        public const string SansAccent = "Latin1_General_CI_AI";

        /// <summary>Vrai si la page est demandée par js/app.js (fenêtre ou liste filtrée).</summary>
        public static bool EstAjax(this HttpRequest requete) =>
            requete.Headers.XRequestedWith == "XMLHttpRequest";

        /// <summary>Garde les personnes dont « prénom nom » ou « nom prénom » contient le texte.</summary>
        public static IQueryable<Adherent> ParNom(this IQueryable<Adherent> query, string texte) =>
            query.Where(a => EF.Functions.Collate(a.Prenom + " " + a.Nom + " " + a.Prenom, SansAccent).Contains(texte));

        /// <summary>Les adhérents avec tout ce qu'il faut pour calculer leur situation.</summary>
        public static IQueryable<Adherent> AvecAbonnements(this GymDbContext context) =>
            context.Adherents.AsNoTracking().AsSplitQuery()
                .Include(a => a.Abonnements).ThenInclude(b => b.TypeAbonnement)
                .Include(a => a.Abonnements).ThenInclude(b => b.Paiements)
                .Include(a => a.Paiements.Where(p => p.AbonnementId == null));
    }
}
