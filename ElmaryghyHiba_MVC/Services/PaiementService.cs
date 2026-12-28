using System.Data;
using System.Globalization;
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
        /// <summary>Valeur de « Payé pour » quand il s'agit de l'inscription.</summary>
        public const string Inscription = "inscription";

        private readonly GymDbContext _context;
        private readonly IParametresService _parametres;

        public PaiementService(GymDbContext context, IParametresService parametres)
        {
            _context = context;
            _parametres = parametres;
        }

        public static List<DuViewModel> CalculerDus(Adherent adherent, decimal tarifInscription)
        {
            var nom = $"{adherent.Prenom} {adherent.Nom}";
            var dus = new List<DuViewModel>();
            if (tarifInscription > 0
                && !adherent.Paiements.Any(p => p.Type == TypePaiement.Inscription && p.Statut == StatutPaiement.Valide))
            {
                dus.Add(new DuViewModel(Inscription, adherent.Id, nom, Affichage.PayePour(null), tarifInscription));
            }
            dus.AddRange(adherent.Abonnements.Where(a => a.ResteAPayer() > 0).OrderBy(a => a.DateDebut)
                .Select(a => new DuViewModel(a.Id.ToString(), adherent.Id, nom, Affichage.PayePour(a), a.ResteAPayer())));
            return dus;
        }

        public async Task<List<DuViewModel>> ListerImpayesAsync()
        {
            var inscription = (await _parametres.LireAsync()).Inscription;
            return (await _context.AvecAbonnements().Where(a => a.EstActif).OrderBy(a => a.Id).ToListAsync())
                .SelectMany(a => CalculerDus(a, inscription)).ToList();
        }

        public async Task<List<DuViewModel>> ListerDusAsync(int adherentId)
        {
            var adherent = await _context.AvecAbonnements().FirstOrDefaultAsync(a => a.Id == adherentId);
            return adherent == null ? [] : CalculerDus(adherent, (await _parametres.LireAsync()).Inscription);
        }

        public async Task<PaiementsIndexViewModel> ListerAsync(string? q, string? mois, ModePaiement? mode,
            int? nombre, int? nombreImpayes)
        {
            var query = Filtrer(q, mois, mode);
            var suite = SuiteViewModel.Creer(await query.CountAsync(), nombre, 25);
            var impayes = await ListerImpayesAsync();
            var suiteImpayes = SuiteViewModel.Creer(impayes.Count, nombreImpayes, 25, "impayes");
            var dates = await _context.Paiements.Select(p => p.DatePaiement).Distinct().ToListAsync();
            return new PaiementsIndexViewModel
            {
                Q = q,
                Mois = mois,
                Mode = mode,
                MoisDisponibles = dates.Select(HeureMaroc.DepuisUtc).Select(d => new DateTime(d.Year, d.Month, 1))
                    .Distinct().OrderDescending().ToList(),
                Impayes = impayes.Take(suiteImpayes.Affiches).ToList(),
                SuiteImpayes = suiteImpayes,
                Lignes = await AvecDetails(query).Take(suite.Affiches).ToListAsync(),
                Suite = suite,
                Total = await query.Where(p => p.Statut == StatutPaiement.Valide).SumAsync(p => p.Montant)
            };
        }

        private IQueryable<Paiement> Filtrer(string? q, string? mois, ModePaiement? mode)
        {
            var query = _context.Paiements.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var ids = _context.Adherents.ParNom(q.Trim()).Select(a => a.Id);
                query = query.Where(p => ids.Contains(p.AdherentId));
            }
            if (DateTime.TryParseExact(mois, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var premier))
            {
                var debut = HeureMaroc.VersUtc(premier);
                var fin = HeureMaroc.VersUtc(premier.AddMonths(1));
                query = query.Where(p => p.DatePaiement >= debut && p.DatePaiement < fin);
            }
            return mode == null ? query : query.Where(p => p.ModePaiement == mode);
        }

        private static IQueryable<Paiement> AvecDetails(IQueryable<Paiement> query) =>
            query.Include(p => p.Adherent)
                .Include(p => p.Abonnement!).ThenInclude(a => a.TypeAbonnement)
                .OrderByDescending(p => p.DatePaiement).ThenByDescending(p => p.Id);

        public Task<Paiement?> TrouverAsync(int id) =>
            _context.Paiements.AsNoTracking().Include(p => p.Adherent).FirstOrDefaultAsync(p => p.Id == id);

        public async Task<ResultatOperation> EnregistrerAsync(PaiementViewModel model)
        {
            // Transaction : le paiement ET le statut de l'abonnement sont enregistrés ensemble, ou pas du tout.
            // Serializable : un double clic ne peut pas enregistrer deux fois la même somme.
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var du = (await ListerDusAsync(model.AdherentId!.Value)).FirstOrDefault(d => d.Cle == model.Objet);
            if (du == null)
            {
                return ResultatOperation.Echec("Choisissez ce qui est payé.", nameof(model.Objet));
            }
            var montant = model.Montant!.Value;
            if (montant > du.Montant)
            {
                return ResultatOperation.Echec($"Il reste seulement {Affichage.Dh(du.Montant)} à payer.", nameof(model.Montant));
            }
            if (du.Cle == Inscription && montant != du.Montant)
            {
                return ResultatOperation.Echec($"L'inscription se paie en une fois : {Affichage.Dh(du.Montant)}.",
                    nameof(model.Montant));
            }
            var date = model.Date!.Value.Date;
            if (date > HeureMaroc.Aujourdhui)
            {
                return ResultatOperation.Echec("La date ne peut pas être dans le futur.", nameof(model.Date));
            }

            var abonnement = du.Cle == Inscription ? null : await _context.Abonnements
                .Include(a => a.Paiements).FirstAsync(a => a.Id == int.Parse(du.Cle));
            var paiement = new Paiement
            {
                AdherentId = du.AdherentId,
                Type = abonnement == null ? TypePaiement.Inscription : TypePaiement.Abonnement,
                Montant = montant,
                DatePaiement = HeureMaroc.VersUtc(date),
                PeriodeDebut = abonnement?.DateDebut,
                PeriodeFin = abonnement?.DateFin,
                ModePaiement = model.Mode!.Value,
                Statut = StatutPaiement.Valide
            };
            if (abonnement == null)
            {
                _context.Paiements.Add(paiement);
            }
            else
            {
                abonnement.Paiements.Add(paiement);
                abonnement.RecalculerStatut(); // RG06 : tout est payé → Actif
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var reste = abonnement?.ResteAPayer() ?? 0;
            return ResultatOperation.Ok(abonnement == null ? $"Inscription payée : {Affichage.Dh(montant)}."
                : reste > 0 ? $"Paiement enregistré. Il reste {Affichage.Dh(reste)} à payer."
                : $"Paiement enregistré. Statut : {abonnement.StatutAu(HeureMaroc.Aujourdhui).Texte()}.", paiement.Id);
        }

        public async Task<ResultatOperation> AnnulerAsync(int id, string motif)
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
            paiement.DateAnnulation = DateTime.UtcNow;
            paiement.MotifAnnulation = motif.Trim();
            paiement.Abonnement?.RecalculerStatut();
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return ResultatOperation.Ok("Paiement annulé.");
        }

        public async Task<byte[]> ExporterCsvAsync(string? q, string? mois, ModePaiement? mode)
        {
            var csv = new StringBuilder();
            void Ligne(params string[] cellules) => csv.AppendJoin(';', cellules.Select(Cellule)).Append("\r\n");

            Ligne("Date", "Nom", "Prénom", "Téléphone", "Payé pour", "Mode", "Montant (DH)", "État", "Motif annulation");
            foreach (var p in await AvecDetails(Filtrer(q, mois, mode)).ToListAsync())
            {
                Ligne(Affichage.Date(HeureMaroc.DepuisUtc(p.DatePaiement)), p.Adherent!.Nom, p.Adherent.Prenom,
                    Affichage.Telephone(p.Adherent.Telephone), Affichage.PayePour(p.Abonnement), p.ModePaiement.Texte(),
                    p.Montant.ToString("0.##", CultureInfo.GetCultureInfo("fr-FR")),
                    p.Statut == StatutPaiement.Annule ? "Annulé" : "Valide", p.MotifAnnulation ?? "");
            }
            // Séparateur « ; » et BOM UTF-8 : le fichier s'ouvre directement dans Excel, avec les accents
            return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        }

        // Guillemets autour du texte, et apostrophe pour qu'Excel n'exécute pas un nom comme une formule
        private static string Cellule(string texte)
        {
            if (texte.Length > 0 && "=+-@".Contains(texte[0]))
            {
                texte = "'" + texte;
            }
            return $"\"{texte.Replace("\"", "\"\"")}\"";
        }
    }
}
