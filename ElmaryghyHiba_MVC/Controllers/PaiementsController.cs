using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG09 : enregistrer un paiement - EG10 : historique - EG12 : impayés - EG20 : export CSV
    [Authorize(Roles = Roles.Gerant)]
    public class PaiementsController : Controller
    {
        private readonly IPaiementService _paiements;

        public PaiementsController(IPaiementService paiements)
        {
            _paiements = paiements;
        }

        public async Task<IActionResult> Index(string? recherche, DateTime? du, DateTime? au)
        {
            ViewData["Recherche"] = recherche;
            ViewData["Du"] = du?.ToString("yyyy-MM-dd");
            ViewData["Au"] = au?.ToString("yyyy-MM-dd");
            return View(await _paiements.ListerAsync(recherche, du, au));
        }

        public async Task<IActionResult> Impayes() => View(await _paiements.ListerImpayesAsync());

        public async Task<IActionResult> ExporterCsv(string? recherche, DateTime? du, DateTime? au) =>
            File(await _paiements.ExporterCsvAsync(recherche, du, au), "text/csv",
                $"paiements-{HeureMaroc.Aujourdhui:yyyy-MM-dd}.csv");

        [HttpGet]
        public async Task<IActionResult> Create(int abonnementId)
        {
            var model = await _paiements.PreparerAsync(abonnementId);
            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaiementViewModel model)
        {
            var preparation = await _paiements.PreparerAsync(model.AbonnementId);
            if (preparation == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var resultat = await _paiements.EnregistrerAsync(model);
                if (resultat.Succes)
                {
                    TempData["Message"] = resultat.Message;
                    return RedirectToAction("Details", "Adherents", new { id = preparation.Abonnement!.AdherentId });
                }
                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            model.Abonnement = preparation.Abonnement;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id, int? adherentId)
        {
            var resultat = await _paiements.AnnulerAsync(id);
            TempData[resultat.Succes ? "Message" : "Erreur"] = resultat.Message;
            return adherentId == null
                ? RedirectToAction(nameof(Index))
                : RedirectToAction("Details", "Adherents", new { id = adherentId });
        }
    }
}
