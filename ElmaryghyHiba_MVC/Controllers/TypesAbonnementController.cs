using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG07 : gérer les types d'abonnement (nom, durée, prix, activités incluses)
    [Authorize(Roles = Roles.Gerant)]
    public class TypesAbonnementController : Controller
    {
        private readonly ICatalogueService _catalogue;

        public TypesAbonnementController(ICatalogueService catalogue)
        {
            _catalogue = catalogue;
        }

        public async Task<IActionResult> Index() => View(await _catalogue.ListerTypesAsync());

        [HttpGet]
        public async Task<IActionResult> Create() =>
            View("Formulaire", new TypeAbonnementViewModel
            {
                ActivitesDisponibles = await _catalogue.ListerActivitesAsync()
            });

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var type = await _catalogue.TrouverTypeAsync(id);
            if (type == null)
            {
                return NotFound();
            }

            return View("Formulaire", new TypeAbonnementViewModel
            {
                Id = type.Id,
                Libelle = type.Libelle,
                DureeMois = type.DureeMois,
                PrixDefaut = type.PrixDefaut,
                ActiviteIds = type.Activites.Select(a => a.ActiviteId).ToList(),
                ActivitesDisponibles = await _catalogue.ListerActivitesAsync()
            });
        }

        // Même action pour l'ajout (Id = 0) et la modification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enregistrer(TypeAbonnementViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultat = await _catalogue.EnregistrerTypeAsync(model);
                if (resultat.Succes)
                {
                    TempData["Message"] = resultat.Message;
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            model.ActivitesDisponibles = await _catalogue.ListerActivitesAsync();
            return View("Formulaire", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var resultat = await _catalogue.SupprimerTypeAsync(id);
            TempData[resultat.Succes ? "Message" : "Erreur"] = resultat.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
