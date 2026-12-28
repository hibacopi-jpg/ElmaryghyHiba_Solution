using System.Diagnostics;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // Site public. Les prix, les horaires et les coordonnées viennent de la base (page Paramètres du gérant).
    public class HomeController : Controller
    {
        private readonly IParametresService _parametres;

        public HomeController(IParametresService parametres)
        {
            _parametres = parametres;
        }

        public Task<IActionResult> Index() => AfficherAsync();
        public Task<IActionResult> Activites() => AfficherAsync();
        public Task<IActionResult> EspaceFemmes() => AfficherAsync();
        public Task<IActionResult> Horaires() => AfficherAsync();
        public Task<IActionResult> Tarifs() => AfficherAsync();
        public Task<IActionResult> Galerie() => AfficherAsync();
        public Task<IActionResult> Faq() => AfficherAsync();
        public Task<IActionResult> Contact() => AfficherAsync();

        /// <summary>Lu chaque minute par js/main.js : la salle est-elle ouverte ?</summary>
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Statut() => Json(await _parametres.StatutDuJourAsync());

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        // Toutes les pages publiques ont le même modèle ; la vue porte le nom de l'action
        private async Task<IActionResult> AfficherAsync()
        {
            var salle = await _parametres.LireAsync();
            salle.Statut = await _parametres.StatutDuJourAsync();
            return View(salle);
        }
    }
}
