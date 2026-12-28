using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class AccesService : IAccesService
    {
        private readonly GymDbContext _context;
        private readonly IQrCodeService _qrCodes;

        public AccesService(GymDbContext context, IQrCodeService qrCodes)
        {
            _context = context;
            _qrCodes = qrCodes;
        }

        public async Task<Acces> ControlerParQrAsync(string jeton)
        {
            // La base ne contient que l'empreinte du jeton : on compare donc les empreintes
            var hash = _qrCodes.Hacher(_qrCodes.NormaliserCode(jeton));
            var qr = await _context.QrCodes.AsNoTracking().FirstOrDefaultAsync(q => q.JetonHash == hash);

            if (qr == null || qr.EstRevoque)
            {
                return await EnregistrerAsync(qr?.AdherentId, MotifsRefus.QrInconnu, TypesControle.Qr);
            }

            var motif = await ChercherMotifRefusAsync(qr.AdherentId);
            return await EnregistrerAsync(qr.AdherentId, motif, TypesControle.Qr);
        }

        public async Task<Acces?> ControlerManuellementAsync(int adherentId)
        {
            if (!await _context.Adherents.AnyAsync(a => a.Id == adherentId))
            {
                return null;
            }

            var motif = await ChercherMotifRefusAsync(adherentId);
            return await EnregistrerAsync(adherentId, motif, TypesControle.Manuel);
        }

        /// <summary>
        /// Règle RG09. Renvoie null si l'accès est autorisé, sinon le motif du refus.
        /// Les conditions sont vérifiées une par une, dans l'ordre.
        /// </summary>
        private async Task<string?> ChercherMotifRefusAsync(int adherentId)
        {
            var jour = HeureMaroc.Aujourdhui;
            var adherent = await _context.Adherents.AsNoTracking()
                .Include(a => a.Abonnements).ThenInclude(b => b.Paiements)
                .FirstAsync(a => a.Id == adherentId);

            // 1. L'adhérent est-il actif ?
            if (!adherent.EstActif)
            {
                return MotifsRefus.AdherentDesactive;
            }

            // 2. A-t-il un abonnement qui contient la date du jour ? (un seul possible grâce à RG05)
            var abonnement = adherent.Abonnements
                .FirstOrDefault(a => a.DateDebut.Date <= jour && a.DateFin.Date >= jour);
            if (abonnement == null)
            {
                return adherent.Abonnements.Any(a => a.StatutAu(jour) == StatutAbonnement.Expire)
                    ? MotifsRefus.AbonnementExpire
                    : MotifsRefus.AucunAbonnement;
            }

            // 3. L'abonnement est-il suspendu ?
            if (abonnement.Statut == StatutAbonnement.Suspendu)
            {
                return MotifsRefus.AbonnementSuspendu;
            }

            // 4. L'abonnement est-il Actif et la date du jour payée ?
            if (abonnement.Statut != StatutAbonnement.Actif || !abonnement.EstPayeAu(jour))
            {
                return MotifsRefus.PaiementRequis;
            }

            return null;
        }

        // RG10 : chaque contrôle est enregistré, autorisé ou refusé
        private async Task<Acces> EnregistrerAsync(int? adherentId, string? motif, string typeControle)
        {
            var acces = new Acces
            {
                AdherentId = adherentId,
                DateHeure = DateTime.UtcNow,
                Resultat = motif == null ? ResultatControle.Autorise : ResultatControle.Refuse,
                Motif = motif,
                TypeControle = typeControle
            };
            _context.Acces.Add(acces);
            await _context.SaveChangesAsync();
            return acces;
        }

        public Task<Acces?> TrouverAsync(int id) =>
            _context.Acces.AsNoTracking().Include(a => a.Adherent).FirstOrDefaultAsync(a => a.Id == id);

        public Task<List<Acces>> ListerAsync(DateTime? du, DateTime? au, string? recherche, int maximum)
        {
            var query = _context.Acces.AsNoTracking().Include(a => a.Adherent).AsQueryable();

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
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                recherche = recherche.Trim();
                query = query.Where(a => a.Adherent != null
                    && ((a.Adherent.Nom + " " + a.Adherent.Prenom).Contains(recherche)
                     || (a.Adherent.Prenom + " " + a.Adherent.Nom).Contains(recherche)
                     || a.Adherent.Telephone.Contains(recherche)));
            }

            return query.OrderByDescending(a => a.DateHeure).Take(maximum).ToListAsync();
        }
    }
}
