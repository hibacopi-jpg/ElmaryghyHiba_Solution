using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG08 : créer et gérer les abonnements - EG11 : actifs, expirés, proches de l'expiration
    [Authorize(Roles = Roles.Gerant)]
    public class AbonnementsController : Controller
    {
        private readonly IAbonnementService _abonnements;
        private readonly IAdherentService _adherents;
        private readonly ICatalogueService _catalogue;

        public AbonnementsController(IAbonnementService abonnements, IAdherentService adherents, ICatalogueService catalogue)
        {
            _abonnements = abonnements;
            _adherents = adherents;
            _catalogue = catalogue;
        }

        public async Task<IActionResult> Index(string? filtre, string? recherche)
        {
            ViewData["Filtre"] = filtre;
            ViewData["Recherche"] = recherche;
            ViewData["Jours"] = _abonnements.JoursProcheExpiration;
            return View(await _abonnements.ListerAsync(filtre, recherche));
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? adherentId)
        {
            return await AfficherFormulaireAsync(new AbonnementViewModel
            {
                AdherentId = adherentId,
                DateDebut = HeureMaroc.Aujourdhui
            });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var abonnement = await _abonnements.TrouverAsync(id);
            if (abonnement == null)
            {
                return NotFound();
            }

            return await AfficherFormulaireAsync(new AbonnementViewModel
            {
                Id = abonnement.Id,
                AdherentId = abonnement.AdherentId,
                TypeAbonnementId = abonnement.TypeAbonnementId,
                DateDebut = abonnement.DateDebut,
                DateFin = abonnement.DateFin,
                Prix = abonnement.Prix
            });
        }

        // Même action pour la création (Id = 0) et la modification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enregistrer(AbonnementViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultat = await _abonnements.EnregistrerAsync(model);
                if (resultat.Succes)
                {
                    TempData["Message"] = resultat.Message;
                    return RedirectToAction("Details", "Adherents", new { id = model.AdherentId });
                }
                ModelState.AddModelError(string.Empty, resultat.Message);
            }
            return await AfficherFormulaireAsync(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Suspendre(int id, int adherentId) =>
            RetourFiche(await _abonnements.SuspendreAsync(id), adherentId);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactiver(int id, int adherentId) =>
            RetourFiche(await _abonnements.ReactiverAsync(id), adherentId);

        private IActionResult RetourFiche(ResultatOperation resultat, int adherentId)
        {
            TempData[resultat.Succes ? "Message" : "Erreur"] = resultat.Message;
            return RedirectToAction("Details", "Adherents", new { id = adherentId });
        }

        private async Task<IActionResult> AfficherFormulaireAsync(AbonnementViewModel model)
        {
            model.Adherents = (await _adherents.RechercherAsync(null))
                .Where(a => a.EstActif || a.Id == model.AdherentId).ToList();
            model.Types = await _catalogue.ListerTypesAsync();
            return View("Formulaire", model);
        }
    }
}
