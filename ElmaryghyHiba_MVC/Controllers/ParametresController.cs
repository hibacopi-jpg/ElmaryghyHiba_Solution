using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // Tarifs, horaires et coordonnées de la salle
    [Authorize(Roles = Roles.Gerant)]
    public class ParametresController : GerantController
    {
        private readonly IParametresService _parametres;

        public ParametresController(IParametresService parametres)
        {
            _parametres = parametres;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _parametres.LireFormulaireAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ParametresViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            TempData["Message"] = (await _parametres.EnregistrerAsync(model)).Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
