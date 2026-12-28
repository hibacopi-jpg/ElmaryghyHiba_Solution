using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    /// <summary>
    /// Base des pages du gérant : toutes demandent le rôle Gerant.
    /// Les formulaires s'ouvrent dans une fenêtre (js/app.js) : la réponse est alors un petit JSON.
    /// Sans JavaScript, la même action fonctionne avec une redirection normale.
    /// </summary>
    [Authorize(Roles = Roles.Gerant)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public abstract class GerantController : Controller
    {
        /// <summary>Affiche le message et reste sur la page (page = adresse utilisée sans JavaScript).</summary>
        protected IActionResult Terminer(ResultatOperation resultat, string page)
        {
            if (Request.EstAjax())
            {
                return Json(new { message = resultat.Message });
            }
            TempData["Message"] = resultat.Message;
            return Redirect(page);
        }

        /// <summary>Ouvre une autre page, qui affichera le message.</summary>
        protected IActionResult Ouvrir(ResultatOperation resultat, string page)
        {
            TempData["Message"] = resultat.Message;
            return Request.EstAjax() ? Json(new { url = page }) : Redirect(page);
        }

        /// <summary>Place l'erreur du service sous le bon champ du formulaire.</summary>
        protected void AjouterErreur(ResultatOperation resultat) =>
            ModelState.AddModelError(resultat.Champ ?? string.Empty, resultat.Message);
    }
}
