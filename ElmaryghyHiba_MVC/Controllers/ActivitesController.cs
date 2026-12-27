using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG17 : gérer les activités proposées par la salle
    [Authorize(Roles = Roles.Gerant)]
    public class ActivitesController : Controller
    {
        private readonly ICatalogueService _catalogue;

        public ActivitesController(ICatalogueService catalogue)
        {
            _catalogue = catalogue;
        }

        public async Task<IActionResult> Index() => View(await _catalogue.ListerActivitesAsync());

        [HttpGet]
        public IActionResult Create() => View("Formulaire", new ActiviteViewModel());

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var activite = await _catalogue.TrouverActiviteAsync(id);
            return activite == null
                ? NotFound()
                : View("Formulaire", new ActiviteViewModel
                {
                    Id = activite.Id,
                    Nom = activite.Nom,
                    Description = activite.Description
                });
        }

        // Même action pour l'ajout (Id = 0) et la modification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enregistrer(ActiviteViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultat = await _catalogue.EnregistrerActiviteAsync(model);
                if (resultat.Succes)
                {
                    TempData["Message"] = resultat.Message;
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, resultat.Message);
            }
            return View("Formulaire", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var resultat = await _catalogue.SupprimerActiviteAsync(id);
            TempData[resultat.Succes ? "Message" : "Erreur"] = resultat.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
