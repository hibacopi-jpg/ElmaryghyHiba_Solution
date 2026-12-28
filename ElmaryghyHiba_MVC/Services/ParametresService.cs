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

        public async Task<ParametresViewModel> LireFormulaireAsync()
        {
            var salle = await LireAsync();
            return new ParametresViewModel
            {
                Tarifs = salle.Types.Select(t => new TarifViewModel
                {
                    TypeId = t.Id,
                    Libelle = t.Libelle,
                    Prix = (int)t.PrixDefaut
                }).ToList(),
                Taekwondo = (int)salle.Taekwondo,
                Inscription = (int)salle.Inscription,
                Horaires = salle.Semaine.Select(h => new HoraireViewModel
                {
                    Jour = h.Jour,
                    Public = h.Public,
                    Ouvre = h.Ouvre,
                    Ferme = h.Ferme
                }).ToList(),
                Telephone = salle.TelephoneAffiche,
                Adresse = salle.Adresse
            };
        }

        public async Task<ResultatOperation> EnregistrerAsync(ParametresViewModel model)
        {
            var reglages = await _context.ParametresSalle.OrderBy(p => p.Id).FirstAsync();
            reglages.Telephone = Affichage.NormaliserTelephone(model.Telephone);
            reglages.Adresse = model.Adresse.Trim();
            reglages.TarifTaekwondo = model.Taekwondo!.Value;
            reglages.TarifInscription = model.Inscription!.Value;

            // Les abonnements déjà créés gardent leur prix : il est copié dans Abonnement.Prix
            foreach (var type in await _context.TypesAbonnement.ToListAsync())
            {
                type.PrixDefaut = model.Tarifs.FirstOrDefault(t => t.TypeId == type.Id)?.Prix ?? type.PrixDefaut;
            }
            foreach (var horaire in await _context.Horaires.ToListAsync())
            {
                if (model.Horaires.FirstOrDefault(h => h.Jour == horaire.Jour) is { } nouveau)
                {
                    horaire.Public = nouveau.Public;
                    horaire.Ouvre = nouveau.Ouvre;
                    horaire.Ferme = nouveau.Ferme;
                }
            }

            await _context.SaveChangesAsync(); // un seul enregistrement : tout ou rien
            return ResultatOperation.Ok("Réglages enregistrés. Le site public est à jour.");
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
