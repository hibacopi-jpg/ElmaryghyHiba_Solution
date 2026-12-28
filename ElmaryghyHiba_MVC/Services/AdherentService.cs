using System.Text.RegularExpressions;
using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class AdherentService : IAdherentService
    {
        private readonly GymDbContext _context;
        private readonly UserManager<Utilisateur> _utilisateurs;
        private readonly IQrCodeService _qrCodes;
        private readonly IParametresService _parametres;

        public AdherentService(GymDbContext context, UserManager<Utilisateur> utilisateurs,
            IQrCodeService qrCodes, IParametresService parametres)
        {
            _context = context;
            _utilisateurs = utilisateurs;
            _qrCodes = qrCodes;
            _parametres = parametres;
        }

        public async Task<AdherentsIndexViewModel> ListerAsync(string? q, Situation? statut, Genre? genre, int? nombre)
        {
            var query = _context.AvecAbonnements();
            if (genre != null)
            {
                query = query.Where(a => a.Genre == genre);
            }
            if (!string.IsNullOrWhiteSpace(q))
            {
                var texte = q.Trim();
                var chiffres = Affichage.NormaliserTelephone(texte);
                query = chiffres.Length > 1 && chiffres.All(char.IsDigit)
                    ? query.Where(a => a.Telephone.Contains(chiffres))
                    : query.ParNom(texte);
            }

            // Le statut dépend des dates et des paiements : il est calculé en C#, pas en SQL
            var jour = HeureMaroc.Aujourdhui;
            var lignes = (await query.OrderBy(a => a.Nom).ThenBy(a => a.Prenom).ToListAsync())
                .Where(a => statut == null || a.SituationAu(jour) == statut).ToList();
            var suite = SuiteViewModel.Creer(lignes.Count, nombre, 40);
            return new AdherentsIndexViewModel
            {
                Q = q,
                Statut = statut,
                Genre = genre,
                Jour = jour,
                Lignes = lignes.Take(suite.Affiches).ToList(),
                Suite = suite
            };
        }

        public Task<List<Adherent>> ListerActifsAsync() =>
            _context.Adherents.AsNoTracking().Where(a => a.EstActif)
                .OrderBy(a => a.Nom).ThenBy(a => a.Prenom).ToListAsync();

        public async Task<Adherent?> TrouverAsync(int id) => await _context.Adherents.FindAsync(id);

        public Task<int?> TrouverIdParUtilisateurAsync(string utilisateurId) =>
            _context.Adherents.Where(a => a.UtilisateurId == utilisateurId && a.EstActif)
                .Select(a => (int?)a.Id).FirstOrDefaultAsync();

        public async Task<FicheAdherentViewModel?> LireFicheAsync(int id, int? nombrePaiements, int? nombreAcces, int pas)
        {
            var adherent = await _context.AvecAbonnements().FirstOrDefaultAsync(a => a.Id == id);
            if (adherent == null)
            {
                return null;
            }

            var jour = HeureMaroc.Aujourdhui;
            var salle = await _parametres.LireAsync();
            var paiements = await _context.Paiements.AsNoTracking()
                .Include(p => p.Abonnement!).ThenInclude(a => a.TypeAbonnement)
                .Where(p => p.AdherentId == id)
                .OrderByDescending(p => p.DatePaiement).ThenByDescending(p => p.Id).ToListAsync();
            var suitePaiements = SuiteViewModel.Creer(paiements.Count, nombrePaiements, pas, "paiements");

            var acces = _context.Acces.AsNoTracking().Where(a => a.AdherentId == id);
            var suiteAcces = SuiteViewModel.Creer(await acces.CountAsync(), nombreAcces, pas, "acces");
            var debutMois = HeureMaroc.VersUtc(new DateTime(jour.Year, jour.Month, 1));
            var code = await _qrCodes.LireCodePersonnelAsync(id);

            return new FicheAdherentViewModel
            {
                Adherent = adherent,
                Jour = jour,
                Abonnement = adherent.AbonnementCourant(jour),
                Situation = adherent.SituationAu(jour),
                Dus = PaiementService.CalculerDus(adherent, salle.Inscription),
                Paiements = paiements.Take(suitePaiements.Affiches).ToList(),
                SuitePaiements = suitePaiements,
                Acces = await acces.OrderByDescending(a => a.DateHeure).ThenByDescending(a => a.Id)
                    .Take(suiteAcces.Affiches).ToListAsync(),
                SuiteAcces = suiteAcces,
                EntreesDuMois = await acces.CountAsync(a => a.Resultat == ResultatControle.Autorise
                    && !a.EstSimulation && a.DateHeure >= debutMois),
                Code = code,
                ImageQr = code == null ? null : _qrCodes.GenererImage(code),
                Salle = salle
            };
        }

        public async Task<ResultatOperation> EnregistrerAsync(AdherentViewModel model)
        {
            // RG02 : un numéro de téléphone n'appartient qu'à une personne
            var telephone = Affichage.NormaliserTelephone(model.Telephone);
            var autre = await _context.Adherents.AsNoTracking()
                .FirstOrDefaultAsync(a => a.Telephone == telephone && a.Id != model.Id);
            if (autre != null)
            {
                return ResultatOperation.Echec($"Ce numéro est déjà utilisé par {autre.Prenom} {autre.Nom}.",
                    nameof(model.Telephone));
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            Adherent? adherent;
            if (model.Id == 0)
            {
                adherent = new Adherent { DateInscription = DateTime.UtcNow, EstActif = true };
                _context.Adherents.Add(adherent);
            }
            else
            {
                adherent = await _context.Adherents.Include(a => a.Utilisateur).FirstOrDefaultAsync(a => a.Id == model.Id);
                if (adherent == null)
                {
                    return ResultatOperation.Echec("Adhérent introuvable.");
                }
            }

            adherent.Prenom = Nettoyer(model.Prenom);
            adherent.Nom = Nettoyer(model.Nom);
            adherent.Telephone = telephone;
            adherent.Genre = model.Genre;
            await _context.SaveChangesAsync();

            if (model.Id == 0)
            {
                await _qrCodes.CreerQrPersonnelAsync(adherent.Id);
            }
            // L'adhérent se connecte avec son téléphone : le compte doit suivre la fiche
            else if (adherent.Utilisateur != null && adherent.Utilisateur.UserName != telephone)
            {
                adherent.Utilisateur.PhoneNumber = telephone;
                var resultat = await _utilisateurs.SetUserNameAsync(adherent.Utilisateur, telephone);
                if (!resultat.Succeeded)
                {
                    // La transaction n'est pas validée : rien n'est enregistré
                    return ResultatOperation.Echec("Ce numéro est déjà utilisé par un autre compte.", nameof(model.Telephone));
                }
            }

            await transaction.CommitAsync();
            return ResultatOperation.Ok(model.Id == 0
                ? $"{adherent.Prenom} {adherent.Nom} est inscrit dans la liste."
                : "Modifications enregistrées.", adherent.Id);
        }

        public async Task<ResultatOperation> ChangerStatutAsync(int id)
        {
            var adherent = await _context.Adherents.FindAsync(id);
            if (adherent == null)
            {
                return ResultatOperation.Echec("Adhérent introuvable.");
            }
            adherent.EstActif = !adherent.EstActif;
            await _context.SaveChangesAsync();
            return ResultatOperation.Ok($"{adherent.Prenom} {adherent.Nom} est "
                + (adherent.EstActif ? "réactivé." : "désactivé."), id);
        }

        // Retire les espaces en trop
        private static string Nettoyer(string texte) => Regex.Replace(texte.Trim(), @"\s+", " ");
    }
}
