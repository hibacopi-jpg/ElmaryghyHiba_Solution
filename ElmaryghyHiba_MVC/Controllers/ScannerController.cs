using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG14 : contrôle à l'entrée. js/scanner.js envoie le code lu et affiche la réponse JSON.
    [Authorize(Roles = Roles.Gerant)]
    public class ScannerController : GerantController
    {
        private readonly IAccesService _acces;

        public ScannerController(IAccesService acces)
        {
            _acces = acces;
        }

        public async Task<IActionResult> Index() => View(await _acces.PreparerScannerAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Controler(ControleViewModel model) =>
            Json(await _acces.ControlerCodeAsync(model.Code,
                model.Camera ? TypesControle.Qr : TypesControle.Code));

        /// <summary>Outils de démonstration : même contrôle, à un autre moment des 7 prochains jours.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Essayer(EssaiViewModel model)
        {
            DateTime? moment = null;
            if (model.Jour is { } jour)
            {
                var ecart = (jour.Date - HeureMaroc.Aujourdhui).Days;
                if (ecart is < 1 or > 7 || model.Heure is { TotalHours: < 0 or >= 24 })
                {
                    return BadRequest();
                }
                moment = jour.Date + (model.Heure ?? TimeSpan.FromHours(18));
            }

            var resultat = model.AdherentId == null
                ? await _acces.ControlerCodeAsync("CODE-INCONNU", TypesControle.Code, moment)
                : await _acces.ControlerAdherentAsync(model.AdherentId.Value, TypesControle.Code, moment);
            return resultat == null ? NotFound() : Json(resultat);
        }
    }
}
