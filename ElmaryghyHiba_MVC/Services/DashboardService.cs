using System.Globalization;
using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class DashboardService : IDashboardService
    {
        private const string Noir = "#111111";
        private const string Jaune = "#ffd100";
        private const int Semaines = 8;

        private readonly GymDbContext _context;
        private readonly IAbonnementService _abonnements;
        private readonly IPaiementService _paiements;
        private readonly IParametresService _parametres;

        public DashboardService(GymDbContext context, IAbonnementService abonnements, IPaiementService paiements,
            IParametresService parametres)
        {
            _context = context;
            _abonnements = abonnements;
            _paiements = paiements;
            _parametres = parametres;
        }

        public async Task<DashboardViewModel> CalculerAsync()
        {
            var jour = HeureMaroc.Aujourdhui;
            var adherents = await _context.AvecAbonnements().ToListAsync();
            var parSituation = adherents.GroupBy(a => a.SituationAu(jour)).ToDictionary(g => g.Key, g => g.Count());
            var impayes = await _paiements.ListerImpayesAsync();
            var revenus = await RevenusParMoisAsync(jour);
            var entrees = await EntreesDepuisAsync(jour.AddDays(1 - Semaines * 7));

            return new DashboardViewModel
            {
                Jour = jour,
                RevenusDuMois = revenus[^1].Valeur,
                EntreesDuJour = entrees.Count(d => d.Date == jour),
                TotalAdherents = adherents.Count,
                Actifs = parSituation.GetValueOrDefault(Situation.Actif),
                Expires = parSituation.GetValueOrDefault(Situation.Expire),
                ExpirentBientot = adherents.Count(a => a.EstActif && a.AbonnementCourant(jour) is { } abonnement
                    && AbonnementService.ExpireBientot(abonnement, jour, _abonnements.JoursProcheExpiration)),
                JoursProcheExpiration = _abonnements.JoursProcheExpiration,
                NombreImpayes = impayes.Count,
                TotalImpayes = impayes.Sum(d => d.Montant),
                DerniersControles = await _context.Acces.AsNoTracking().Include(a => a.Adherent)
                    .OrderByDescending(a => a.DateHeure).ThenByDescending(a => a.Id).Take(6).ToListAsync(),
                RevenusParMois = revenus,
                AdherentsParStatut = new (Situation Situation, string Nom, string Couleur)[]
                    {
                        (Situation.Actif, "Actif", "#2b7a3d"), (Situation.Attente, "En attente", Jaune),
                        (Situation.Expire, "Expiré", "#b3170c"), (Situation.Suspendu, "Suspendu", "#77776f"),
                        (Situation.Aucun, "Sans abo.", "#a9a9a1"), (Situation.Desactive, "Désactivé", "#cfcfc8")
                    }
                    .Where(s => parSituation.ContainsKey(s.Situation))
                    .Select(s => new PointGraphique(s.Nom, parSituation[s.Situation], s.Couleur)).ToList(),
                EntreesParJour = (await _parametres.LireAsync()).Semaine
                    .Where(h => h.Public != PublicJour.Ferme)
                    .Select(h => new PointGraphique(Affichage.Jours[h.Jour][..3],
                        Math.Round(entrees.Count(d => (int)d.DayOfWeek == h.Jour) / (decimal)Semaines, 1, MidpointRounding.AwayFromZero),
                        h.Public == PublicJour.Femmes ? Jaune : Noir)).ToList()
            };
        }

        // Paiements validés des 6 derniers mois, regroupés selon le mois au Maroc
        private async Task<List<PointGraphique>> RevenusParMoisAsync(DateTime jour)
        {
            var debutMois = new DateTime(jour.Year, jour.Month, 1);
            var depuis = HeureMaroc.VersUtc(debutMois.AddMonths(-5));
            var paiements = (await _context.Paiements.AsNoTracking()
                    .Where(p => p.Statut == StatutPaiement.Valide && p.DatePaiement >= depuis)
                    .Select(p => new { p.DatePaiement, p.Montant }).ToListAsync())
                .Select(p => new { Date = HeureMaroc.DepuisUtc(p.DatePaiement), p.Montant }).ToList();
            return Enumerable.Range(-5, 6).Select(i => debutMois.AddMonths(i)).Select(m => new PointGraphique(
                m.ToString("MMM", CultureInfo.GetCultureInfo("fr-FR")),
                paiements.Where(p => p.Date >= m && p.Date < m.AddMonths(1)).Sum(p => p.Montant),
                m == debutMois ? Jaune : Noir)).ToList();
        }

        // Moments (heure du Maroc) des entrées autorisées, sans les simulations
        private async Task<List<DateTime>> EntreesDepuisAsync(DateTime debut)
        {
            var depuis = HeureMaroc.VersUtc(debut);
            var fin = HeureMaroc.VersUtc(HeureMaroc.Aujourdhui.AddDays(1));
            return (await _context.Acces
                    .Where(a => a.Resultat == ResultatControle.Autorise && !a.EstSimulation
                             && a.DateHeure >= depuis && a.DateHeure < fin)
                    .Select(a => a.DateHeure).ToListAsync())
                .Select(HeureMaroc.DepuisUtc).ToList();
        }
    }
}
