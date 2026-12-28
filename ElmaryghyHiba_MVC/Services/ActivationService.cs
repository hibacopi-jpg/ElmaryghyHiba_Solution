using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Services
{
    public class ActivationService : IActivationService
    {
        private static readonly TimeSpan Duree = TimeSpan.FromHours(48); // RG11

        private readonly GymDbContext _context;
        private readonly IQrCodeService _qrCodes;
        private readonly UserManager<Utilisateur> _utilisateurs;

        public ActivationService(GymDbContext context, IQrCodeService qrCodes, UserManager<Utilisateur> utilisateurs)
        {
            _context = context;
            _qrCodes = qrCodes;
            _utilisateurs = utilisateurs;
        }

        public async Task<string?> GenererJetonAsync(int adherentId)
        {
            var adherent = await _context.Adherents.Include(a => a.TokensActivation)
                .FirstOrDefaultAsync(a => a.Id == adherentId);
            if (adherent == null || !adherent.EstActif || adherent.UtilisateurId != null)
            {
                return null;
            }

            foreach (var ancien in adherent.TokensActivation)
            {
                ancien.EstUtilise = true;
            }

            var jeton = _qrCodes.GenererJeton();
            adherent.TokensActivation.Add(new TokenActivation
            {
                JetonHash = _qrCodes.Hacher(jeton), // le jeton lui-même n'est jamais enregistré
                DateExpiration = DateTime.UtcNow.Add(Duree)
            });
            await _context.SaveChangesAsync();
            return jeton;
        }

        public async Task<TokenActivation?> TrouverValideAsync(string? jeton)
        {
            if (string.IsNullOrWhiteSpace(jeton))
            {
                return null;
            }

            var hash = _qrCodes.Hacher(jeton);
            var maintenant = DateTime.UtcNow;
            return await _context.TokensActivation.Include(t => t.Adherent)
                .FirstOrDefaultAsync(t => t.JetonHash == hash && !t.EstUtilise && t.DateExpiration > maintenant
                                       && t.Adherent!.EstActif && t.Adherent.UtilisateurId == null);
        }

        public async Task<ResultatOperation> ActiverAsync(string jeton, string motDePasse)
        {
            // Tout ou rien : compte, rôle, jeton et QR personnel
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var token = await TrouverValideAsync(jeton);
            if (token == null)
            {
                return ResultatOperation.Echec("Ce lien d'activation n'est plus valable.");
            }

            var adherent = token.Adherent!;
            var utilisateur = new Utilisateur
            {
                UserName = adherent.Telephone,
                PhoneNumber = adherent.Telephone,
                PhoneNumberConfirmed = true,
                Email = adherent.Email
            };

            var resultat = await _utilisateurs.CreateAsync(utilisateur, motDePasse);
            if (resultat.Succeeded)
            {
                resultat = await _utilisateurs.AddToRoleAsync(utilisateur, Roles.Adherent);
            }
            if (!resultat.Succeeded)
            {
                return ResultatOperation.Echec(string.Join(" ", resultat.Errors.Select(e => e.Description)));
            }

            token.EstUtilise = true;
            adherent.UtilisateurId = utilisateur.Id;
            await _context.SaveChangesAsync();
            // La carte déjà imprimée doit continuer à marcher : on crée un QR seulement s'il n'y en a pas
            if (await _qrCodes.LireCodePersonnelAsync(adherent.Id) == null)
            {
                await _qrCodes.CreerQrPersonnelAsync(adherent.Id);
            }

            await transaction.CommitAsync();
            return ResultatOperation.Ok("Compte activé. Connectez-vous avec votre téléphone et votre mot de passe.");
        }
    }
}
