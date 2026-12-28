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

        public AbonnementService(GymDbContext context, IConfiguration configuration)
        {
            _context = context;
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

        public Task<List<Abonnement>> ListerAsync(string? filtre = null, string? recherche = null)
        {
            var jour = HeureMaroc.Aujourdhui;
            var limite = jour.AddDays(JoursProcheExpiration);

            var query = _context.Abonnements.AsNoTracking()
                .Include(a => a.Adherent)
                .Include(a => a.TypeAbonnement)
                .Include(a => a.Paiements)
                .AsQueryable();

            query = filtre switch
            {
                "actifs" => query.Where(a => a.Statut == StatutAbonnement.Actif && a.DateFin >= jour),
                "attente" => query.Where(a => a.Statut == StatutAbonnement.EnAttentePaiement && a.DateFin >= jour),
                "suspendus" => query.Where(a => a.Statut == StatutAbonnement.Suspendu && a.DateFin >= jour),
                "expires" => query.Where(a => a.DateFin < jour),
                "proches" => query.Where(a => a.Statut != StatutAbonnement.Suspendu
                                           && a.DateDebut <= jour && a.DateFin >= jour && a.DateFin <= limite),
                _ => query
            };

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                recherche = recherche.Trim();
                query = query.Where(a => (a.Adherent!.Nom + " " + a.Adherent.Prenom).Contains(recherche)
                                      || (a.Adherent.Prenom + " " + a.Adherent.Nom).Contains(recherche)
                                      || a.Adherent.Telephone.Contains(recherche));
            }

            return query.OrderBy(a => a.DateFin).ToListAsync();
        }

        public Task<Abonnement?> TrouverAsync(int id) =>
            _context.Abonnements
                .Include(a => a.Adherent)
                .Include(a => a.TypeAbonnement)
                .Include(a => a.Paiements)
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task<ResultatOperation> EnregistrerAsync(AbonnementViewModel model)
        {
            var type = await _context.TypesAbonnement.FindAsync(model.TypeAbonnementId);
            if (type == null || !await _context.Adherents.AnyAsync(a => a.Id == model.AdherentId))
            {
                return ResultatOperation.Echec("Adhérent ou type d'abonnement introuvable.");
            }

            // RG03 : date de fin et prix proposés d'après le type.
            // Exemple : 1 mois à partir du 01/03 se termine le 31/03 (dernier jour inclus).
            var debut = model.DateDebut!.Value.Date;
            var fin = model.DateFin?.Date ?? debut.AddMonths(type.DureeMois).AddDays(-1);
            var prix = model.Prix ?? type.PrixDefaut;

            if (fin <= debut)
            {
                return ResultatOperation.Echec("La date de fin doit être postérieure à la date de début.");
            }

            // RG05 : pas de chevauchement avec un autre abonnement du même adhérent
            var conflit = await _context.Abonnements.AsNoTracking().FirstOrDefaultAsync(a =>
                a.AdherentId == model.AdherentId && a.Id != model.Id
                && a.DateDebut <= fin && a.DateFin >= debut);
            if (conflit != null)
            {
                return ResultatOperation.Echec(
                    $"Cet adhérent a déjà un abonnement du {conflit.DateDebut:dd/MM/yyyy} au {conflit.DateFin:dd/MM/yyyy}. "
                    + "Les périodes ne doivent pas se chevaucher.");
            }

            Abonnement? abonnement;
            if (model.Id == 0)
            {
                abonnement = new Abonnement
                {
                    AdherentId = model.AdherentId!.Value,
                    Statut = StatutAbonnement.EnAttentePaiement // RG06
                };
                _context.Abonnements.Add(abonnement);
            }
            else
            {
                abonnement = await TrouverAsync(model.Id);
                if (abonnement == null || abonnement.AdherentId != model.AdherentId)
                {
                    return ResultatOperation.Echec("Abonnement introuvable.");
                }

                // RG07 : les paiements validés doivent rester dans les dates de l'abonnement
                if (abonnement.Paiements.Any(p => p.Statut == StatutPaiement.Valide
                                               && (p.PeriodeDebut < debut || p.PeriodeFin > fin)))
                {
                    return ResultatOperation.Echec(
                        "Un paiement validé couvre une période en dehors de ces dates. Annulez-le d'abord.");
                }
            }

            abonnement.TypeAbonnementId = type.Id;
            abonnement.DateDebut = debut;
            abonnement.DateFin = fin;
            abonnement.Prix = prix;
            abonnement.RecalculerStatut();

            await _context.SaveChangesAsync();
            return ResultatOperation.Ok(model.Id == 0
                ? "Abonnement créé. Il est en attente de paiement."
                : "Abonnement modifié.");
        }

        public async Task<ResultatOperation> SuspendreAsync(int id)
        {
            var abonnement = await TrouverAsync(id);
            if (abonnement == null || abonnement.StatutAu(HeureMaroc.Aujourdhui) == StatutAbonnement.Expire)
            {
                return ResultatOperation.Echec("Seul un abonnement non expiré peut être suspendu.");
            }

            abonnement.Statut = StatutAbonnement.Suspendu;
            await _context.SaveChangesAsync();
            return ResultatOperation.Ok("Abonnement suspendu.");
        }

        public async Task<ResultatOperation> ReactiverAsync(int id)
        {
            var abonnement = await TrouverAsync(id);
            if (abonnement == null || abonnement.Statut != StatutAbonnement.Suspendu)
            {
                return ResultatOperation.Echec("Cet abonnement n'est pas suspendu.");
            }

            // Il redevient Actif ou En attente, selon les paiements déjà enregistrés
            abonnement.Statut = abonnement.StatutSelonPaiements();
            await _context.SaveChangesAsync();
            return ResultatOperation.Ok($"Suspension levée. Statut : {abonnement.Statut.Texte()}.");
        }
    }
}
