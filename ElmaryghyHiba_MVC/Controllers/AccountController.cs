using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG01 et EC02 : connexion et déconnexion
    public class AccountController : Controller
    {
        private readonly SignInManager<Utilisateur> _connexion;
        private readonly GymDbContext _context;

        public AccountController(SignInManager<Utilisateur> connexion, GymDbContext context)
        {
            _connexion = connexion;
            _context = context;
        }

        [HttpGet]
        public IActionResult Connexion(string? returnUrl) =>
            User.IsInRole(Roles.Gerant) || User.IsInRole(Roles.Adherent)
                ? OuvrirEspace(User.IsInRole(Roles.Gerant))
                : View(new LoginViewModel { ReturnUrl = returnUrl });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Connexion(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Le gérant se connecte avec son e-mail, l'adhérent avec son téléphone
            var identifiant = model.Identifiant.Trim();
            var nom = identifiant.Contains('@') ? identifiant : Affichage.NormaliserTelephone(identifiant);
            var utilisateur = await _connexion.UserManager.FindByNameAsync(nom);

            // Le compte est bloqué quelques minutes après 5 mots de passe faux
            var resultat = utilisateur == null
                ? Microsoft.AspNetCore.Identity.SignInResult.Failed
                : await _connexion.CheckPasswordSignInAsync(utilisateur, model.MotDePasse, lockoutOnFailure: true);
            if (!resultat.Succeeded)
            {
                ModelState.AddModelError(string.Empty, resultat.IsLockedOut
                    ? "Trop d'essais. Ce compte est bloqué quelques minutes."
                    : "Identifiant ou mot de passe incorrect.");
                return View(model);
            }

            if (await _context.Adherents.AnyAsync(a => a.UtilisateurId == utilisateur!.Id && !a.EstActif))
            {
                ModelState.AddModelError(string.Empty, "Ce compte est désactivé. Contactez la salle.");
                return View(model);
            }

            await _connexion.SignInAsync(utilisateur!, isPersistent: false);

            // Url.IsLocalUrl évite d'être redirigé vers un site externe
            return Url.IsLocalUrl(model.ReturnUrl)
                ? Redirect(model.ReturnUrl!)
                : OuvrirEspace(await _connexion.UserManager.IsInRoleAsync(utilisateur!, Roles.Gerant));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deconnexion()
        {
            await _connexion.SignOutAsync();
            return RedirectToAction(nameof(Connexion));
        }

        // Page affichée quand le rôle ne permet pas d'ouvrir la page (test T6)
        [HttpGet]
        public IActionResult AccesRefuse()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

        // Redirection selon le rôle
        private IActionResult OuvrirEspace(bool estGerant) =>
            RedirectToAction("Index", estGerant ? "Dashboard" : "EspaceAdherent");
    }
}
