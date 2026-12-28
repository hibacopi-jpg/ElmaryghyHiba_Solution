using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class CatalogueService : ICatalogueService
    {
        private readonly GymDbContext _context;

        public CatalogueService(GymDbContext context)
        {
            _context = context;
        }

        // ---------- Types d'abonnement ----------
        public Task<List<TypeAbonnement>> ListerTypesAsync() =>
            _context.TypesAbonnement.AsNoTracking()
                .Include(t => t.Activites).ThenInclude(ta => ta.Activite)
                .OrderBy(t => t.DureeMois).ThenBy(t => t.Libelle)
                .ToListAsync();

        public Task<TypeAbonnement?> TrouverTypeAsync(int id) =>
            _context.TypesAbonnement.Include(t => t.Activites).FirstOrDefaultAsync(t => t.Id == id);

        public async Task<ResultatOperation> EnregistrerTypeAsync(TypeAbonnementViewModel model)
        {
            var libelle = model.Libelle.Trim();
            if (await _context.TypesAbonnement.AnyAsync(t => t.Libelle == libelle && t.Id != model.Id))
            {
                return ResultatOperation.Echec("Un type d'abonnement porte déjà ce nom.", nameof(model.Libelle));
            }

            TypeAbonnement? type;
            if (model.Id == 0)
            {
                type = new TypeAbonnement();
                _context.TypesAbonnement.Add(type);
            }
            else
            {
                type = await TrouverTypeAsync(model.Id);
                if (type == null)
                {
                    return ResultatOperation.Echec("Type d'abonnement introuvable.");
                }
            }

            if (type.DureeMois == 1 && model.DureeMois != 1
                && !await _context.TypesAbonnement.AnyAsync(t => t.DureeMois == 1 && t.Id != model.Id))
            {
                return ResultatOperation.Echec("Gardez au moins un type d'un mois : le site affiche son prix.",
                    nameof(model.DureeMois));
            }

            type.Libelle = libelle;
            type.DureeMois = model.DureeMois!.Value;
            type.PrixDefaut = model.PrixDefaut!.Value;

            // Relation N-N : on retire les activités décochées, puis on ajoute les nouvelles
            var choisies = await _context.Activites
                .Where(a => model.ActiviteIds.Contains(a.Id)).Select(a => a.Id).ToListAsync();
            foreach (var lien in type.Activites.Where(l => !choisies.Contains(l.ActiviteId)).ToList())
            {
                type.Activites.Remove(lien);
            }
            foreach (var activiteId in choisies.Where(id => type.Activites.All(l => l.ActiviteId != id)).ToList())
            {
                type.Activites.Add(new TypeAbonnementActivite { ActiviteId = activiteId });
            }

            await _context.SaveChangesAsync();
            return ResultatOperation.Ok("Type d'abonnement enregistré.");
        }

        public async Task<ResultatOperation> SupprimerTypeAsync(int id)
        {
            var type = await TrouverTypeAsync(id);
            if (type == null)
            {
                return ResultatOperation.Echec("Type d'abonnement introuvable.");
            }

            if (await _context.Abonnements.AnyAsync(a => a.TypeAbonnementId == id))
            {
                return ResultatOperation.Echec(
                    "Ce type est utilisé par des abonnements : il ne peut pas être supprimé.");
            }

            // Le site affiche partout le prix d'un mois
            if (type.DureeMois == 1 && !await _context.TypesAbonnement.AnyAsync(t => t.DureeMois == 1 && t.Id != id))
            {
                return ResultatOperation.Echec("Gardez au moins un type d'un mois : le site affiche son prix.");
            }

            _context.TypesAbonnement.Remove(type);
            await _context.SaveChangesAsync();
            return ResultatOperation.Ok("Type d'abonnement supprimé.");
        }

        // ---------- Activités ----------
        public Task<List<Activite>> ListerActivitesAsync() =>
            _context.Activites.AsNoTracking()
                .Include(a => a.TypesAbonnement).ThenInclude(ta => ta.TypeAbonnement)
                .OrderBy(a => a.Nom)
                .ToListAsync();

        public async Task<Activite?> TrouverActiviteAsync(int id) => await _context.Activites.FindAsync(id);

        public async Task<ResultatOperation> EnregistrerActiviteAsync(ActiviteViewModel model)
        {
            var nom = model.Nom.Trim();
            if (await _context.Activites.AnyAsync(a => a.Nom == nom && a.Id != model.Id))
            {
                return ResultatOperation.Echec("Une activité porte déjà ce nom.", nameof(model.Nom));
            }

            Activite? activite;
            if (model.Id == 0)
            {
                activite = new Activite();
                _context.Activites.Add(activite);
            }
            else
            {
                activite = await TrouverActiviteAsync(model.Id);
                if (activite == null)
                {
                    return ResultatOperation.Echec("Activité introuvable.");
                }
            }

            activite.Nom = nom;
            activite.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            await _context.SaveChangesAsync();
            return ResultatOperation.Ok("Activité enregistrée.");
        }

        public async Task<ResultatOperation> SupprimerActiviteAsync(int id)
        {
            var activite = await TrouverActiviteAsync(id);
            if (activite == null)
            {
                return ResultatOperation.Echec("Activité introuvable.");
            }

            _context.Activites.Remove(activite);
            await _context.SaveChangesAsync();
            return ResultatOperation.Ok("Activité supprimée.");
        }
    }
}
