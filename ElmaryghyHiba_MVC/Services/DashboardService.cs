using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly GymDbContext _context;
        private readonly IAbonnementService _abonnements;
        private readonly IPaiementService _paiements;
        private readonly IAccesService _acces;

        public DashboardService(GymDbContext context, IAbonnementService abonnements,
            IPaiementService paiements, IAccesService acces)
        {
            _context = context;
            _abonnements = abonnements;
            _paiements = paiements;
            _acces = acces;
        }

        public async Task<DashboardViewModel> CalculerAsync()
        {
            var jour = HeureMaroc.Aujourdhui;
            var debutMois = new DateTime(jour.Year, jour.Month, 1);
            var mois = Enumerable.Range(0, 6).Select(i => debutMois.AddMonths(i - 5)).ToList();

            var inscriptions = await _context.Adherents.Select(a => a.DateInscription).ToListAsync();
            var statuts = (await _context.Abonnements.AsNoTracking().ToListAsync())
                .GroupBy(a => a.StatutAu(jour)).ToDictionary(g => g.Key, g => g.Count());

            // Paiements validés des 6 derniers mois, regroupés selon le mois au Maroc
            var depuis = HeureMaroc.VersUtc(mois[0]);
            var paiements = (await _context.Paiements.AsNoTracking()
                    .Where(p => p.Statut == StatutPaiement.Valide && p.DatePaiement >= depuis)
                    .Select(p => new { p.DatePaiement, p.Montant }).ToListAsync())
                .Select(p => new { Date = HeureMaroc.DepuisUtc(p.DatePaiement), p.Montant }).ToList();

            decimal RevenusDe(DateTime m) =>
                paiements.Where(p => p.Date >= m && p.Date < m.AddMonths(1)).Sum(p => p.Montant);

            return new DashboardViewModel
            {
                TotalAdherents = inscriptions.Count,
                AdherentsActifs = await _context.Adherents.CountAsync(a => a.EstActif),
                AbonnementsExpires = statuts.GetValueOrDefault(StatutAbonnement.Expire),
                AbonnementsProches = (await _abonnements.ListerAsync("proches")).Count,
                JoursProcheExpiration = _abonnements.JoursProcheExpiration,
                PaiementsEnAttente = (await _paiements.ListerImpayesAsync()).Count,
                RevenusDuMois = RevenusDe(debutMois),
                DernieresEntrees = await _acces.ListerAsync(null, null, null, 8),

                RevenusParMois = mois.Select(m => new PointGraphique(m.ToString("MMM yyyy"), RevenusDe(m))).ToList(),
                AdherentsParMois = mois.Select(m => new PointGraphique(m.ToString("MMM yyyy"),
                    inscriptions.Count(i => HeureMaroc.DepuisUtc(i) < m.AddMonths(1)))).ToList(),
                AbonnementsParStatut = Enum.GetValues<StatutAbonnement>()
                    .Select(s => new PointGraphique(s.Texte(), statuts.GetValueOrDefault(s))).ToList()
            };
        }
    }
}
