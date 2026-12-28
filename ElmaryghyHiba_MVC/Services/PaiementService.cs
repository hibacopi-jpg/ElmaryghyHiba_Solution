using System.Text;
using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class PaiementService : IPaiementService
    {
        private readonly GymDbContext _context;

        public PaiementService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<PaiementViewModel?> PreparerAsync(int abonnementId)
        {
            var abonnement = await TrouverAbonnementAsync(abonnementId);
            if (abonnement == null)
            {
                return null;
            }

            // On propose la première période qui n'est pas encore payée
            var debut = abonnement.DateDebut;
            while (debut <= abonnement.DateFin && abonnement.EstPayeAu(debut))
            {
                debut = debut.AddDays(1);
            }

            var dejaPaye = abonnement.Paiements.Where(p => p.Statut == StatutPaiement.Valide).Sum(p => p.Montant);
            var reste = abonnement.Prix - dejaPaye;

            return new PaiementViewModel
            {
                AbonnementId = abonnement.Id,
                Abonnement = abonnement,
                Montant = reste > 0 ? reste : null,
                DatePaiement = HeureMaroc.Aujourdhui,
                PeriodeDebut = debut <= abonnement.DateFin ? debut : null,
                PeriodeFin = debut <= abonnement.DateFin ? abonnement.DateFin : null,
                ModePaiement = ModePaiement.Especes
            };
        }

        public async Task<ResultatOperation> EnregistrerAsync(PaiementViewModel model)
        {
            // Transaction : le paiement ET le statut de l'abonnement sont enregistrés ensemble, ou pas du tout
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var abonnement = await TrouverAbonnementAsync(model.AbonnementId);
            if (abonnement == null)
            {
                return ResultatOperation.Echec("Abonnement introuvable.");
            }

            var debut = model.PeriodeDebut!.Value.Date;
            var fin = model.PeriodeFin!.Value.Date;
            var date = model.DatePaiement!.Value.Date;

            if (fin < debut)
            {
                return ResultatOperation.Echec("La fin de la période doit être après son début.");
            }
            if (debut < abonnement.DateDebut || fin > abonnement.DateFin)
            {
                return ResultatOperation.Echec("La période payée doit être comprise dans les dates de l'abonnement.");
            }
            if (date > HeureMaroc.Aujourdhui)
            {
                return ResultatOperation.Echec("La date du paiement ne peut pas être dans le futur.");
            }
            if (abonnement.Paiements.Any(p => p.Statut == StatutPaiement.Valide
                                           && p.PeriodeDebut <= fin && p.PeriodeFin >= debut))
            {
                return ResultatOperation.Echec("Un paiement validé couvre déjà une partie de cette période.");
            }

            abonnement.Paiements.Add(new Paiement
            {
                AdherentId = abonnement.AdherentId,
                Montant = model.Montant!.Value,
                // Aujourd'hui : heure exacte. Date passée : on garde seulement le jour.
                DatePaiement = date == HeureMaroc.Aujourdhui ? DateTime.UtcNow : HeureMaroc.VersUtc(date),
                PeriodeDebut = debut,
                PeriodeFin = fin,
                ModePaiement = model.ModePaiement!.Value,
                Statut = StatutPaiement.Valide
            });
            abonnement.RecalculerStatut(); // RG06

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var statut = abonnement.StatutAu(HeureMaroc.Aujourdhui);
            return ResultatOperation.Ok($"Paiement enregistré. Statut de l'abonnement : {statut.Texte()}.");
        }

        public async Task<ResultatOperation> AnnulerAsync(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var paiement = await _context.Paiements
                .Include(p => p.Abonnement!).ThenInclude(a => a.Paiements)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (paiement == null || paiement.Statut == StatutPaiement.Annule)
            {
                return ResultatOperation.Echec("Paiement introuvable ou déjà annulé.");
            }

            paiement.Statut = StatutPaiement.Annule;
            paiement.Abonnement?.RecalculerStatut();

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return ResultatOperation.Ok("Paiement annulé. Il reste visible dans l'historique.");
        }

        public Task<List<Paiement>> ListerAsync(string? recherche, DateTime? du, DateTime? au)
        {
            var query = _context.Paiements.AsNoTracking()
                .Include(p => p.Adherent)
                .Include(p => p.Abonnement!).ThenInclude(a => a.TypeAbonnement)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                recherche = recherche.Trim();
                query = query.Where(p => (p.Adherent!.Nom + " " + p.Adherent.Prenom).Contains(recherche)
                                      || (p.Adherent.Prenom + " " + p.Adherent.Nom).Contains(recherche)
                                      || p.Adherent.Telephone.Contains(recherche));
            }
            if (du != null)
            {
                var debut = HeureMaroc.VersUtc(du.Value.Date);
                query = query.Where(p => p.DatePaiement >= debut);
            }
            if (au != null)
            {
                var fin = HeureMaroc.VersUtc(au.Value.Date.AddDays(1));
                query = query.Where(p => p.DatePaiement < fin);
            }

            return query.OrderByDescending(p => p.DatePaiement).ToListAsync();
        }

        public async Task<List<Abonnement>> ListerImpayesAsync()
        {
            var jour = HeureMaroc.Aujourdhui;
            var enCours = await _context.Abonnements.AsNoTracking()
                .Include(a => a.Adherent)
                .Include(a => a.TypeAbonnement)
                .Include(a => a.Paiements)
                .Where(a => a.DateDebut <= jour && a.DateFin >= jour)
                .OrderBy(a => a.DateDebut)
                .ToListAsync();
            return enCours.Where(a => a.EstImpayeAu(jour)).ToList();
        }

        public async Task<byte[]> ExporterCsvAsync(string? recherche, DateTime? du, DateTime? au)
        {
            var csv = new StringBuilder("Date;Adhérent;Téléphone;Type;Période du;Au;Montant (DH);Mode;Statut\r\n");
            foreach (var p in await ListerAsync(recherche, du, au))
            {
                csv.AppendJoin(';',
                    HeureMaroc.DepuisUtc(p.DatePaiement).ToString("dd/MM/yyyy HH:mm"),
                    Proteger($"{p.Adherent!.Prenom} {p.Adherent.Nom}"),
                    p.Adherent.Telephone,
                    Proteger(p.Abonnement?.TypeAbonnement?.Libelle ?? "Inscription"),
                    p.PeriodeDebut?.ToString("dd/MM/yyyy"),
                    p.PeriodeFin?.ToString("dd/MM/yyyy"),
                    p.Montant.ToString("0.00"),
                    p.ModePaiement.Texte(),
                    p.Statut.Texte()).Append("\r\n");
            }

            // Le BOM UTF-8 permet à Excel d'afficher correctement les accents
            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        }

        // Guillemets autour du texte, et apostrophe pour qu'Excel n'exécute pas un nom comme une formule
        private static string Proteger(string texte)
        {
            if (texte.Length > 0 && "=+-@".Contains(texte[0]))
            {
                texte = "'" + texte;
            }
            return $"\"{texte.Replace("\"", "\"\"")}\"";
        }

        private Task<Abonnement?> TrouverAbonnementAsync(int id) =>
            _context.Abonnements
                .Include(a => a.Adherent)
                .Include(a => a.TypeAbonnement)
                .Include(a => a.Paiements)
                .FirstOrDefaultAsync(a => a.Id == id);
    }
}
