using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG08 : créer et gérer les abonnements - EG11 : actifs, expirés, proches de l'expiration
    [Authorize(Roles = Roles.Gerant)]
    public class AbonnementsController : GerantController
    {
        private readonly IAbonnementService _abonnements;

        public AbonnementsController(IAbonnementService abonnements)
        {
            _abonnements = abonnements;
        }

        public async Task<IActionResult> Index(string? q, string? statut, int? type, int? nombre) =>
            View(await _abonnements.ListerAsync(q, statut, type, nombre));

        [HttpGet]
        public async Task<IActionResult> Create(int? adherentId) => Formulaire(await _abonnements.PreparerAsync(adherentId, null));

        [HttpGet]
        public async Task<IActionResult> Edit(int id) => Formulaire(await _abonnements.PreparerAsync(null, id));

        /// <summary>Appelé par js/formulaires.js à chaque changement : date de fin et prix (RG03).</summary>
        [HttpGet]
        public async Task<IActionResult> Calculer(int? adherentId, int typeId, Formule formule, DateTime? debut)
        {
            var calcul = await _abonnements.CalculerAsync(adherentId, typeId, formule, debut);
            return Json(new
            {
                debut = calcul.Debut == null ? "" : Affichage.DateChamp(calcul.Debut.Value),
                fin = calcul.Fin == null ? "Choisissez une date de début" : Affichage.Date(calcul.Fin.Value),
                prix = Affichage.Dh(calcul.Prix)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enregistrer(AbonnementViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultat = await _abonnements.EnregistrerAsync(model);
                if (resultat.Succes)
                {
                    return Terminer(resultat, Url.Action("Details", "Adherents", new { id = model.AdherentId })!);
                }
                AjouterErreur(resultat);
            }
            await _abonnements.CompleterAsync(model);
            return View("Formulaire", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Suspendre(int id) =>
            Terminer(await _abonnements.ChangerSuspensionAsync(id), Url.Action(nameof(Index))!);

        private IActionResult Formulaire(AbonnementViewModel? model) =>
            model == null ? NotFound() : View("Formulaire", model);
    }
}
