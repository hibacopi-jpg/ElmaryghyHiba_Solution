using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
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
        public IActionResult Login(string? returnUrl) =>
            User.Identity!.IsAuthenticated
                ? RedirectToAction("Index", "Home")
                : View(new LoginViewModel { ReturnUrl = returnUrl });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Le compte est bloqué quelques minutes après 5 mots de passe faux
            var resultat = await _connexion.PasswordSignInAsync(
                model.Identifiant.Trim(), model.MotDePasse, model.ResterConnecte, lockoutOnFailure: true);

            if (!resultat.Succeeded)
            {
                ModelState.AddModelError(string.Empty, resultat.IsLockedOut
                    ? "Trop d'essais. Compte bloqué quelques minutes."
                    : "Identifiant ou mot de passe incorrect.");
                return View(model);
            }

            var nom = model.Identifiant.Trim();
            if (await _context.Adherents.AnyAsync(a => a.Utilisateur!.UserName == nom && !a.EstActif))
            {
                await _connexion.SignOutAsync();
                ModelState.AddModelError(string.Empty, "Votre fiche est désactivée. Contactez le gérant.");
                return View(model);
            }

            // Url.IsLocalUrl évite d'être redirigé vers un site externe
            return Url.IsLocalUrl(model.ReturnUrl)
                ? Redirect(model.ReturnUrl!)
                : RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _connexion.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        // Page affichée quand le rôle ne permet pas d'ouvrir la page (test T6)
        [HttpGet]
        public IActionResult AccesRefuse()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }
    }
}
