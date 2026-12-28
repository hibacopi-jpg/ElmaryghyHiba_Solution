using System.Security.Claims;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EC02 à EC06 : l'adhérent consulte ses informations, sans rien modifier (RG15)
    [Authorize(Roles = Roles.Adherent)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EspaceAdherentController : Controller
    {
        private readonly IAdherentService _adherents;

        public EspaceAdherentController(IAdherentService adherents)
        {
            _adherents = adherents;
        }

        public Task<IActionResult> Index() => AfficherAsync();
        public Task<IActionResult> Abonnement() => AfficherAsync();
        public Task<IActionResult> Paiements(int? paiements) => AfficherAsync(paiements: paiements);
        public Task<IActionResult> Entrees(int? acces) => AfficherAsync(acces: acces);
        public Task<IActionResult> Profil() => AfficherAsync();

        // La fiche est toujours celle du compte connecté : aucun numéro dans l'adresse,
        // donc impossible de lire la fiche d'une autre personne.
        private async Task<IActionResult> AfficherAsync(int? paiements = null, int? acces = null)
        {
            var id = await _adherents.TrouverIdParUtilisateurAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (id == null)
            {
                // Compte désactivé depuis la connexion : on ferme la session
                await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                TempData["Message"] = "Ce compte est désactivé. Contactez la salle.";
                return RedirectToAction("Connexion", "Account");
            }
            FicheAdherentViewModel? fiche = await _adherents.LireFicheAsync(id.Value, paiements, acces, 25);
            return View(fiche);
        }
    }
}
