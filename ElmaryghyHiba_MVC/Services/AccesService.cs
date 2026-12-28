using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class AccesService : IAccesService
    {
        private readonly GymDbContext _context;
        private readonly IQrCodeService _qrCodes;
        private readonly IParametresService _parametres;

        public AccesService(GymDbContext context, IQrCodeService qrCodes, IParametresService parametres)
        {
            _context = context;
            _qrCodes = qrCodes;
            _parametres = parametres;
        }

        public async Task<ResultatControleViewModel> ControlerCodeAsync(string? code, string typeControle, DateTime? momentSimule)
        {
            // La base ne contient que l'empreinte du code : on compare donc les empreintes
            var propre = _qrCodes.NormaliserCode(code);
            var hash = _qrCodes.Hacher(propre);
            var adherentId = await _context.QrCodes.Where(q => q.JetonHash == hash && !q.EstRevoque)
                .Select(q => (int?)q.AdherentId).FirstOrDefaultAsync();
            return await ControlerAsync(adherentId, propre, typeControle, momentSimule);
        }

        public async Task<ResultatControleViewModel?> ControlerAdherentAsync(int adherentId, string typeControle, DateTime? momentSimule) =>
            await _context.Adherents.AnyAsync(a => a.Id == adherentId)
                ? await ControlerAsync(adherentId, null, typeControle, momentSimule)
                : null;

        private async Task<ResultatControleViewModel> ControlerAsync(int? adherentId, string? code, string typeControle, DateTime? momentSimule)
        {
            var moment = momentSimule ?? HeureMaroc.Maintenant;
            var salle = await _parametres.LireAsync();
            var adherent = adherentId == null
                ? null
                : await _context.AvecAbonnements().FirstAsync(a => a.Id == adherentId);
            var motif = ChercherMotifRefus(adherent, moment, salle);

            // RG10 : chaque contrôle est enregistré, autorisé ou refusé
            _context.Acces.Add(new Acces
            {
                AdherentId = adherentId,
                DateHeure = HeureMaroc.VersUtc(moment),
                Resultat = motif == null ? ResultatControle.Autorise : ResultatControle.Refuse,
                Motif = motif,
                TypeControle = typeControle,
                CodeInconnu = adherentId == null ? code?[..Math.Min(code.Length, 60)] : null,
                EstSimulation = momentSimule != null
            });
            await _context.SaveChangesAsync();

            var abonnement = adherent?.AbonnementCourant(moment);
            return new ResultatControleViewModel
            {
                Autorise = motif == null,
                Motif = motif,
                Nom = adherent == null ? null : $"{adherent.Prenom} {adherent.Nom}",
                Initiales = adherent == null ? null : Affichage.Initiales(adherent.Prenom, adherent.Nom),
                Abonnement = abonnement == null
                    ? null
                    : $"{abonnement.TypeAbonnement!.Libelle}, jusqu’au {Affichage.Date(abonnement.DateFin)}",
                Moment = Affichage.Moment(moment),
                Simulation = momentSimule != null
            };
        }

        /// <summary>
        /// Règle RG09. Renvoie null si l'accès est autorisé, sinon la raison du refus.
        /// Les conditions sont vérifiées une par une, dans l'ordre.
        /// </summary>
        public static string? ChercherMotifRefus(Adherent? adherent, DateTime moment, SalleViewModel salle)
        {
            // 1. Le code appartient-il à quelqu'un ?
            if (adherent == null)
            {
                return MotifsRefus.QrInconnu;
            }

            // 2. L'adhérent est-il actif ?
            if (!adherent.EstActif)
            {
                return MotifsRefus.AdherentDesactive;
            }

            // 3. A-t-il un abonnement qui contient ce jour, non suspendu et payé ?
            var abonnement = adherent.AbonnementCourant(moment);
            if (abonnement == null || abonnement.DateDebut > moment.Date)
            {
                return MotifsRefus.AucunAbonnement;
            }
            switch (abonnement.StatutAu(moment))
            {
                case StatutAbonnement.Expire: return MotifsRefus.AbonnementExpire;
                case StatutAbonnement.Suspendu: return MotifsRefus.AbonnementSuspendu;
                case StatutAbonnement.EnAttentePaiement: return MotifsRefus.PaiementRequis;
            }

            // 4. La journée est-elle réservée aux femmes ou aux hommes ?
            if (adherent.Genre == null)
            {
                return MotifsRefus.GenreManquant;
            }
            var horaire = salle.Horaires[(int)moment.DayOfWeek];
            if (horaire.Public == PublicJour.Femmes && adherent.Genre != Genre.Femme)
            {
                return MotifsRefus.JourneeFemmes;
            }
            if (horaire.Public == PublicJour.Hommes && adherent.Genre != Genre.Homme)
            {
                return MotifsRefus.JourneeHommes;
            }

            // 5. La salle est-elle ouverte à cette heure ?
            return horaire.EstOuverteA(moment) ? null : MotifsRefus.SalleFermee;
        }

        public async Task<AccesIndexViewModel> ListerAsync(string? q, DateTime? du, DateTime? au, string? resultat, int? nombre)
        {
            var query = _context.Acces.AsNoTracking();
            if (du != null)
            {
                var debut = HeureMaroc.VersUtc(du.Value.Date);
                query = query.Where(a => a.DateHeure >= debut);
            }
            if (au != null)
            {
                var fin = HeureMaroc.VersUtc(au.Value.Date.AddDays(1));
                query = query.Where(a => a.DateHeure < fin);
            }
            if (resultat is "oui" or "non")
            {
                var voulu = resultat == "oui" ? ResultatControle.Autorise : ResultatControle.Refuse;
                query = query.Where(a => a.Resultat == voulu);
            }
            if (!string.IsNullOrWhiteSpace(q))
            {
                var texte = q.Trim();
                var ids = _context.Adherents.ParNom(texte).Select(a => a.Id);
                query = query.Where(a => a.AdherentId == null
                    ? ("Inconnu " + a.CodeInconnu).Contains(texte)
                    : ids.Contains(a.AdherentId.Value));
            }

            var suite = SuiteViewModel.Creer(await query.CountAsync(), nombre, 25);
            return new AccesIndexViewModel
            {
                Q = q,
                Du = du,
                Au = au,
                Resultat = resultat,
                Refuses = await query.CountAsync(a => a.Resultat == ResultatControle.Refuse),
                Lignes = await query.Include(a => a.Adherent)
                    .OrderByDescending(a => a.DateHeure).ThenByDescending(a => a.Id).Take(suite.Affiches).ToListAsync(),
                Suite = suite
            };
        }

        public async Task<ScannerViewModel> PreparerScannerAsync()
        {
            var salle = await _parametres.LireAsync();
            var jour = HeureMaroc.Aujourdhui;
            var adherents = await _context.AvecAbonnements().OrderBy(a => a.Id).ToListAsync();

            var model = new ScannerViewModel();
            for (var i = 1; i <= 7; i++)
            {
                var date = jour.AddDays(i);
                var ouvert = salle.Horaires[(int)date.DayOfWeek].Public;
                model.Jours.Add((date, $"{Affichage.Jours[(int)date.DayOfWeek]} {Affichage.Date(date)[..5]}, "
                    + (ouvert == PublicJour.Ferme ? "fermé" : $"journée {ouvert.Classe()}")));
            }

            void Proposer(string cas, Situation situation, Genre? genre = null)
            {
                var a = adherents.FirstOrDefault(x => x.SituationAu(jour) == situation && (genre == null || x.Genre == genre));
                if (a != null)
                {
                    model.Essais.Add((cas, a.Id, $"{a.Prenom} {a.Nom}"));
                }
            }
            Proposer("Actif, homme", Situation.Actif, Genre.Homme);
            Proposer("Active, femme", Situation.Actif, Genre.Femme);
            Proposer("Expiré", Situation.Expire);
            Proposer("Impayé", Situation.Attente);
            Proposer("Suspendu", Situation.Suspendu);
            Proposer("Désactivé", Situation.Desactive);
            return model;
        }
    }
}
