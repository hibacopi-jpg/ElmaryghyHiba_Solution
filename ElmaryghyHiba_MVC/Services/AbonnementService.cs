using System.Data;
using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class AbonnementService : IAbonnementService
    {
        private readonly GymDbContext _context;
        private readonly IParametresService _parametres;
        private readonly IAdherentService _adherents;

        public AbonnementService(GymDbContext context, IParametresService parametres, IAdherentService adherents,
            IConfiguration configuration)
        {
            _context = context;
            _parametres = parametres;
            _adherents = adherents;
            JoursProcheExpiration = configuration.GetValue("GymManager:JoursProcheExpiration", 7);
        }

        public int JoursProcheExpiration { get; }

        /// <summary>
        /// Prix = prix du type (sauf taekwondo seul) + taekwondo x nombre de mois (sauf musculation).
        /// Exemple : trimestriel complet = 600 + 150 x 3 = 1050 DH.
        /// </summary>
        public static decimal CalculerPrix(TypeAbonnement type, Formule formule, decimal tarifTaekwondo) =>
            (formule == Formule.Taekwondo ? 0 : type.PrixDefaut)
            + (formule == Formule.Musculation ? 0 : tarifTaekwondo * type.DureeMois);

        /// <summary>1 mois à partir du 01/03 se termine le 31/03 (dernier jour compris).</summary>
        public static DateTime CalculerFin(DateTime debut, int mois) => debut.Date.AddMonths(mois).AddDays(-1);

        /// <summary>Actif aujourd'hui et terminé dans les prochains jours.</summary>
        public static bool ExpireBientot(Abonnement a, DateTime jour, int jours) =>
            a.StatutAu(jour) == StatutAbonnement.Actif && a.ContientLe(jour) && a.DateFin <= jour.AddDays(jours);

        public async Task<AbonnementsIndexViewModel> ListerAsync(string? q, string? statut, int? type, int? nombre)
        {
            var jour = HeureMaroc.Aujourdhui;
            var limite = jour.AddDays(JoursProcheExpiration);
            var query = _context.Abonnements.AsNoTracking();
            query = statut switch
            {
                "actif" => query.Where(a => a.Statut == StatutAbonnement.Actif && a.DateFin >= jour),
                "attente" => query.Where(a => a.Statut == StatutAbonnement.EnAttentePaiement && a.DateFin >= jour),
                "suspendu" => query.Where(a => a.Statut == StatutAbonnement.Suspendu && a.DateFin >= jour),
                "expire" => query.Where(a => a.DateFin < jour),
                "bientot" => query.Where(a => a.Statut == StatutAbonnement.Actif && a.Adherent!.EstActif
                                           && a.DateDebut <= jour && a.DateFin >= jour && a.DateFin <= limite),
                _ => query
            };
            if (type != null)
            {
                query = query.Where(a => a.TypeAbonnementId == type);
            }
            if (!string.IsNullOrWhiteSpace(q))
            {
                var ids = _context.Adherents.ParNom(q.Trim()).Select(a => a.Id);
                query = query.Where(a => ids.Contains(a.AdherentId));
            }

            var suite = SuiteViewModel.Creer(await query.CountAsync(), nombre, 25);
            return new AbonnementsIndexViewModel
            {
                Q = q,
                Statut = statut,
                Type = type,
                Jour = jour,
                JoursProcheExpiration = JoursProcheExpiration,
                Types = (await _parametres.LireAsync()).Types,
                Lignes = await query.Include(a => a.Adherent).Include(a => a.TypeAbonnement).Include(a => a.Paiements)
                    .OrderByDescending(a => a.DateDebut).ThenByDescending(a => a.Id)
                    .Take(suite.Affiches).ToListAsync(),
                Suite = suite
            };
        }

        public async Task<AbonnementViewModel?> PreparerAsync(int? adherentId, int? id)
        {
            var model = new AbonnementViewModel { AdherentId = adherentId, Formule = Formule.Musculation };
            if (id != null)
            {
                var abonnement = await TrouverAsync(id.Value);
                if (abonnement == null)
                {
                    return null;
                }
                model.Id = abonnement.Id;
                model.AdherentId = abonnement.AdherentId;
                model.TypeAbonnementId = abonnement.TypeAbonnementId;
                model.Formule = abonnement.Formule;
                model.DateDebut = abonnement.DateDebut;
            }
            else if (adherentId != null && await _adherents.TrouverAsync(adherentId.Value) == null)
            {
                return null;
            }

            model.TypeAbonnementId ??= (await _parametres.LireAsync()).Types.FirstOrDefault()?.Id;
            model.DateDebut ??= adherentId == null ? HeureMaroc.Aujourdhui : await ProchainDebutAsync(adherentId.Value);
            model.AdherentFixe = model.AdherentId != null;
            await CompleterAsync(model);
            return model;
        }

        public async Task CompleterAsync(AbonnementViewModel model)
        {
            model.Types = (await _parametres.LireAsync()).Types;
            model.Adherents = await _adherents.ListerActifsAsync();
            if (model.AdherentFixe && await _adherents.TrouverAsync(model.AdherentId ?? 0) is { } adherent)
            {
                model.NomAdherent = $"{adherent.Prenom} {adherent.Nom}";
            }
            if (model.TypeAbonnementId != null && model.Formule != null)
            {
                model.Calcul = await CalculerAsync(null, model.TypeAbonnementId.Value, model.Formule.Value, model.DateDebut);
            }
        }

        public async Task<CalculAbonnement> CalculerAsync(int? adherentId, int typeId, Formule formule, DateTime? debut)
        {
            var salle = await _parametres.LireAsync();
            var type = salle.Types.FirstOrDefault(t => t.Id == typeId);
            if (debut == null && adherentId != null)
            {
                debut = await ProchainDebutAsync(adherentId.Value);
            }
            return type == null
                ? new CalculAbonnement(debut, null, 0)
                : new CalculAbonnement(debut, debut == null ? null : CalculerFin(debut.Value, type.DureeMois),
                    CalculerPrix(type, formule, salle.Taekwondo));
        }

        // Premier jour libre : aujourd'hui, ou le lendemain du dernier abonnement
        private async Task<DateTime> ProchainDebutAsync(int adherentId)
        {
            var jour = HeureMaroc.Aujourdhui;
            var fin = await _context.Abonnements.Where(a => a.AdherentId == adherentId)
                .MaxAsync(a => (DateTime?)a.DateFin);
            return fin >= jour ? fin.Value.AddDays(1) : jour;
        }

        public async Task<ResultatOperation> EnregistrerAsync(AbonnementViewModel model)
        {
            // Serializable : deux enregistrements en même temps ne peuvent pas créer deux périodes qui se chevauchent
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var salle = await _parametres.LireAsync();
            var type = salle.Types.FirstOrDefault(t => t.Id == model.TypeAbonnementId);
            if (type == null)
            {
                return ResultatOperation.Echec("Choisissez une durée.", nameof(model.TypeAbonnementId));
            }
            var adherent = await _context.Adherents.FindAsync(model.AdherentId);
            if (adherent == null)
            {
                return ResultatOperation.Echec("Choisissez un adhérent.", nameof(model.AdherentId));
            }
            if (!adherent.EstActif)
            {
                return ResultatOperation.Echec(
                    "Cet adhérent est désactivé. Réactivez-le avant de créer un abonnement.", nameof(model.AdherentId));
            }

            Abonnement? abonnement = null;
            if (model.Id != 0)
            {
                abonnement = await TrouverAsync(model.Id);
                if (abonnement == null || abonnement.AdherentId != adherent.Id)
                {
                    return ResultatOperation.Echec("Abonnement introuvable.");
                }
                if (abonnement.ResteAPayer() < abonnement.Prix)
                {
                    return ResultatOperation.Echec("Cet abonnement a déjà un paiement : il ne peut plus être modifié.",
                        nameof(model.DateDebut));
                }
            }

            // RG05 : pas de chevauchement avec un autre abonnement de la même personne
            var debut = model.DateDebut!.Value.Date;
            var fin = CalculerFin(debut, type.DureeMois);
            var conflit = await _context.Abonnements.AsNoTracking().FirstOrDefaultAsync(a =>
                a.AdherentId == adherent.Id && a.Id != model.Id && a.DateDebut <= fin && a.DateFin >= debut);
            if (conflit != null)
            {
                return ResultatOperation.Echec("Un abonnement couvre déjà la période du "
                    + $"{Affichage.Date(conflit.DateDebut)} au {Affichage.Date(conflit.DateFin)}.", nameof(model.DateDebut));
            }

            if (abonnement == null)
            {
                abonnement = new Abonnement { AdherentId = adherent.Id };
                _context.Abonnements.Add(abonnement);
            }
            abonnement.TypeAbonnementId = type.Id;
            abonnement.Formule = model.Formule!.Value;
            abonnement.DateDebut = debut;
            abonnement.DateFin = fin;
            abonnement.Prix = CalculerPrix(type, abonnement.Formule, salle.Taekwondo);
            abonnement.RecalculerStatut(); // RG06 : en attente tant que rien n'est payé
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return ResultatOperation.Ok(model.Id == 0
                ? "Abonnement créé. Il sera actif après le paiement."
                : "Abonnement modifié.", abonnement.Id);
        }

        public async Task<ResultatOperation> ChangerSuspensionAsync(int id)
        {
            var abonnement = await TrouverAsync(id);
            if (abonnement == null || abonnement.StatutAu(HeureMaroc.Aujourdhui) == StatutAbonnement.Expire)
            {
                return ResultatOperation.Echec("Un abonnement terminé ne peut pas être suspendu.");
            }

            var suspendre = abonnement.Statut != StatutAbonnement.Suspendu;
            // Suspension levée : il redevient actif ou en attente, selon ce qui est déjà payé
            abonnement.Statut = suspendre ? StatutAbonnement.Suspendu : abonnement.StatutSelonPaiements();
            await _context.SaveChangesAsync();
            return ResultatOperation.Ok(suspendre ? "Abonnement suspendu." : "Suspension levée.");
        }

        private Task<Abonnement?> TrouverAsync(int id) =>
            _context.Abonnements.Include(a => a.Paiements).FirstOrDefaultAsync(a => a.Id == id);
    }
}
