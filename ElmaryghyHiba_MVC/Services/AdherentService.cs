using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class AdherentService : IAdherentService
    {
        private readonly GymDbContext _context;
        private readonly UserManager<Utilisateur> _utilisateurs;

        public AdherentService(GymDbContext context, UserManager<Utilisateur> utilisateurs)
        {
            _context = context;
            _utilisateurs = utilisateurs;
        }

        public async Task<List<Adherent>> RechercherAsync(string? recherche)
        {
            var query = _context.Adherents.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                recherche = recherche.Trim();
                query = query.Where(a => (a.Nom + " " + a.Prenom).Contains(recherche)
                                      || (a.Prenom + " " + a.Nom).Contains(recherche)
                                      || a.Telephone.Contains(recherche));
            }

            return await query.OrderBy(a => a.Nom).ThenBy(a => a.Prenom).ToListAsync();
        }

        public async Task<Adherent?> TrouverAsync(int id) => await _context.Adherents.FindAsync(id);

        public Task<Adherent?> TrouverFicheAsync(int id) =>
            Fiches().FirstOrDefaultAsync(a => a.Id == id);

        public Task<Adherent?> TrouverParUtilisateurAsync(string utilisateurId) =>
            Fiches().FirstOrDefaultAsync(a => a.UtilisateurId == utilisateurId);

        private IQueryable<Adherent> Fiches() =>
            _context.Adherents.AsNoTracking().AsSplitQuery()
                .Include(a => a.Abonnements.OrderByDescending(b => b.DateDebut)).ThenInclude(b => b.TypeAbonnement)
                .Include(a => a.Abonnements).ThenInclude(b => b.Paiements)
                .Include(a => a.Paiements.OrderByDescending(p => p.DatePaiement))
                .Include(a => a.HistoriqueAcces.OrderByDescending(h => h.DateHeure).Take(10))
                .Include(a => a.QrCodes);

        public Task<bool> TelephoneExisteAsync(string telephone, int? saufId = null) =>
            _context.Adherents.AnyAsync(a => a.Telephone == telephone && a.Id != saufId);

        public async Task<Adherent> CreerAsync(AdherentCreateViewModel model)
        {
            var adherent = new Adherent
            {
                Nom = model.Nom.Trim(),
                Prenom = model.Prenom.Trim(),
                Telephone = model.Telephone,
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                DateInscription = DateTime.UtcNow,
                EstActif = true
            };

            _context.Adherents.Add(adherent);
            await _context.SaveChangesAsync();
            return adherent;
        }

        public async Task<bool> ModifierAsync(AdherentEditViewModel model)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var adherent = await _context.Adherents.Include(a => a.Utilisateur)
                .FirstOrDefaultAsync(a => a.Id == model.Id);
            if (adherent == null)
            {
                return false;
            }

            adherent.Nom = model.Nom.Trim();
            adherent.Prenom = model.Prenom.Trim();
            adherent.Telephone = model.Telephone;
            adherent.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();

            await _context.SaveChangesAsync();

            // L'adhérent se connecte avec son téléphone : le compte doit suivre la fiche
            if (adherent.Utilisateur != null && adherent.Utilisateur.UserName != model.Telephone)
            {
                adherent.Utilisateur.PhoneNumber = model.Telephone;
                var resultat = await _utilisateurs.SetUserNameAsync(adherent.Utilisateur, model.Telephone);
                if (!resultat.Succeeded)
                {
                    return false; // la transaction n'est pas validée : rien n'est enregistré
                }
            }

            await transaction.CommitAsync();
            return true;
        }

        public async Task<Adherent?> ChangerStatutAsync(int id)
        {
            var adherent = await _context.Adherents.FindAsync(id);
            if (adherent == null)
            {
                return null;
            }

            adherent.EstActif = !adherent.EstActif;
            await _context.SaveChangesAsync();
            return adherent;
        }
    }
}
