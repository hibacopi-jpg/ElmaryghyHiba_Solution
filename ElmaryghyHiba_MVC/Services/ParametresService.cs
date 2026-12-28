using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class ParametresService : IParametresService
    {
        private readonly GymDbContext _context;
        private SalleViewModel? _salle; // lu une seule fois par page

        public ParametresService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<SalleViewModel> LireAsync()
        {
            if (_salle != null)
            {
                return _salle;
            }

            var reglages = await _context.ParametresSalle.AsNoTracking().OrderBy(p => p.Id).FirstAsync();
            _salle = new SalleViewModel
            {
                Telephone = reglages.Telephone,
                Adresse = reglages.Adresse,
                Taekwondo = reglages.TarifTaekwondo,
                Inscription = reglages.TarifInscription,
                Types = await _context.TypesAbonnement.AsNoTracking()
                    .OrderBy(t => t.DureeMois).ThenBy(t => t.Id).ToListAsync(),
                Horaires = await _context.Horaires.AsNoTracking().ToDictionaryAsync(h => h.Jour)
            };
            return _salle;
        }

        public async Task<StatutSalle> StatutDuJourAsync()
        {
            var salle = await LireAsync();
            var maintenant = HeureMaroc.Maintenant;
            var jour = (int)maintenant.DayOfWeek;
            var horaire = salle.Horaires[jour];
            if (horaire.EstOuverteA(maintenant))
            {
                return new StatutSalle(true, $"Ouvert maintenant – journée {horaire.Public.Classe()}", jour);
            }

            // On cherche la prochaine ouverture, aujourd'hui puis les 7 jours suivants
            for (var i = 0; i < 8; i++)
            {
                var suivant = salle.Horaires[(jour + i) % 7];
                if (suivant.Public == PublicJour.Ferme || (i == 0 && maintenant.Hour >= suivant.Ouvre))
                {
                    continue;
                }
                var quand = i == 0 ? "aujourd'hui" : i == 1 ? "demain" : Affichage.Jours[suivant.Jour];
                return new StatutSalle(false, $"Fermé – ouvre {quand} à {Affichage.Heure(suivant.Ouvre)}, "
                    + $"journée {suivant.Public.Classe()}", jour);
            }
            return new StatutSalle(false, "Fermé", jour);
        }
    }
}
