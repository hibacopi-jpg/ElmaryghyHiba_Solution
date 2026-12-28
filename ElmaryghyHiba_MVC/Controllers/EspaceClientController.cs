using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EC03 à EC07 : espace de l'adhérent.
    // RG15 : lecture seule (aucune action POST) et uniquement ses propres données,
    // car l'adhérent est trouvé avec le compte connecté, jamais avec un numéro dans l'adresse.
    [Authorize(Roles = Roles.Adherent)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EspaceClientController : Controller
    {
        private readonly IAdherentService _adherents;
        private readonly IQrCodeService _qrCodes;
        private readonly SignInManager<Utilisateur> _connexion;

        public EspaceClientController(IAdherentService adherents, IQrCodeService qrCodes,
            SignInManager<Utilisateur> connexion)
        {
            _adherents = adherents;
            _qrCodes = qrCodes;
            _connexion = connexion;
        }

        public async Task<IActionResult> Index()
        {
            var adherent = await TrouverConnecteAsync();
            if (adherent == null)
            {
                return await DeconnecterAsync();
            }

            var jour = HeureMaroc.Aujourdhui;
            var abonnement =
                adherent.Abonnements.FirstOrDefault(a => a.DateDebut <= jour && a.DateFin >= jour)
                ?? adherent.Abonnements.Where(a => a.DateDebut > jour).MinBy(a => a.DateDebut)
                ?? adherent.Abonnements.MaxBy(a => a.DateFin);

            // Pour un abonnement futur, on regarde à partir de son premier jour
            var reference = abonnement != null && abonnement.DateDebut > jour ? abonnement.DateDebut : jour;

            return View(new EspaceClientViewModel
            {
                Adherent = adherent,
                Abonnement = abonnement,
                ProchaineEcheance = abonnement?.PayeJusquAu(reference)
            });
        }

        public async Task<IActionResult> MonQr()
        {
            var adherent = await TrouverConnecteAsync();
            if (adherent == null)
            {
                return await DeconnecterAsync();
            }

            var jeton = await _qrCodes.LireJetonPersonnelAsync(adherent.Id);
            ViewData["Jeton"] = jeton;
            ViewData["Image"] = jeton == null ? null : _qrCodes.GenererImage(jeton);
            return View();
        }

        private async Task<Adherent?> TrouverConnecteAsync()
        {
            var adherent = await _adherents.TrouverParUtilisateurAsync(_connexion.UserManager.GetUserId(User)!);
            return adherent is { EstActif: true } ? adherent : null;
        }

        private async Task<IActionResult> DeconnecterAsync()
        {
            await _connexion.SignOutAsync();
            TempData["Erreur"] = "Votre fiche est désactivée. Contactez le gérant.";
            return RedirectToAction("Connexion", "Account");
        }
    }
}
