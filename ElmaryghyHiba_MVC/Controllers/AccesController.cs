using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG14 : scan - EG15 : contrôle manuel - EG16 : historique des entrées
    [Authorize(Roles = Roles.Gerant)]
    public class AccesController : Controller
    {
        private const int MaximumLignes = 300;
        private readonly IAccesService _acces;

        public AccesController(IAccesService acces)
        {
            _acces = acces;
        }

        public async Task<IActionResult> Index(DateTime? du, DateTime? au, string? recherche)
        {
            ViewData["Du"] = du?.ToString("yyyy-MM-dd");
            ViewData["Au"] = au?.ToString("yyyy-MM-dd");
            ViewData["Recherche"] = recherche;
            ViewData["Maximum"] = MaximumLignes;
            return View(await _acces.ListerAsync(du, au, recherche, MaximumLignes));
        }

        [HttpGet]
        public IActionResult Scanner() => View();

        // Reçoit le jeton lu par la caméra ou saisi à la main
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Scanner(string? jeton)
        {
            if (string.IsNullOrWhiteSpace(jeton))
            {
                TempData["Erreur"] = "Scannez un QR Code ou saisissez le jeton.";
                return RedirectToAction(nameof(Scanner));
            }

            var acces = await _acces.ControlerParQrAsync(jeton);
            return RedirectToAction(nameof(Resultat), new { id = acces.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ControleManuel(int adherentId)
        {
            var acces = await _acces.ControlerManuellementAsync(adherentId);
            return acces == null ? NotFound() : RedirectToAction(nameof(Resultat), new { id = acces.Id });
        }

        // Page séparée : actualiser le résultat n'enregistre pas une deuxième entrée
        public async Task<IActionResult> Resultat(int id)
        {
            var acces = await _acces.TrouverAsync(id);
            return acces == null ? NotFound() : View(acces);
        }
    }
}
