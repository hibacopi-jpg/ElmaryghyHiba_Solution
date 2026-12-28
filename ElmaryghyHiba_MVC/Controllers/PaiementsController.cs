using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG09 : enregistrer un paiement - EG10 : historique - EG12 : impayés - EG20 : export CSV
    [Authorize(Roles = Roles.Gerant)]
    public class PaiementsController : GerantController
    {
        private readonly IPaiementService _paiements;
        private readonly IAdherentService _adherents;

        public PaiementsController(IPaiementService paiements, IAdherentService adherents)
        {
            _paiements = paiements;
            _adherents = adherents;
        }

        public async Task<IActionResult> Index(string? q, string? mois, ModePaiement? mode, int? nombre, int? impayes) =>
            View(await _paiements.ListerAsync(q, mois, mode, nombre, impayes));

        public async Task<IActionResult> ExporterCsv(string? q, string? mois, ModePaiement? mode) =>
            File(await _paiements.ExporterCsvAsync(q, mois, mode), "text/csv",
                $"paiements-zone7-{Affichage.DateChamp(HeureMaroc.Aujourdhui)}.csv");

        /// <summary>Appelé par js/formulaires.js quand on choisit une personne : ce qu'elle doit.</summary>
        [HttpGet]
        public async Task<IActionResult> Dus(int adherentId) =>
            Json((await _paiements.ListerDusAsync(adherentId))
                .Select(d => new { cle = d.Cle, montant = d.Montant, texte = $"{d.Libelle} ({Affichage.Dh(d.Montant)})" }));

        [HttpGet]
        public async Task<IActionResult> Create(int? adherentId, string? objet)
        {
            var model = new PaiementViewModel
            {
                AdherentId = adherentId,
                Objet = objet,
                Date = HeureMaroc.Aujourdhui,
                Mode = ModePaiement.Especes
            };
            await RemplirListesAsync(model);
            var du = model.Dus.FirstOrDefault(d => d.Cle == objet) ?? model.Dus.FirstOrDefault();
            model.Objet = du?.Cle;
            model.Montant = (int?)du?.Montant;
            return View("Formulaire", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enregistrer(PaiementViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultat = await _paiements.EnregistrerAsync(model);
                if (resultat.Succes)
                {
                    return Terminer(resultat, Url.Action("Details", "Adherents", new { id = model.AdherentId })!);
                }
                AjouterErreur(resultat);
            }
            await RemplirListesAsync(model);
            return View("Formulaire", model);
        }

        // ---------- Annuler (RG07 : la ligne reste dans l'historique) ----------

        [HttpGet]
        public async Task<IActionResult> Annuler(int id)
        {
            var paiement = await _paiements.TrouverAsync(id);
            return paiement == null ? NotFound() : View(new AnnulationPaiementViewModel { Id = id, Paiement = paiement });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(AnnulationPaiementViewModel model)
        {
            if (ModelState.IsValid)
            {
                return Terminer(await _paiements.AnnulerAsync(model.Id, model.Motif), Url.Action(nameof(Index))!);
            }
            model.Paiement = await _paiements.TrouverAsync(model.Id);
            return model.Paiement == null ? NotFound() : View(model);
        }

        private async Task RemplirListesAsync(PaiementViewModel model)
        {
            model.Adherents = await _adherents.ListerActifsAsync();
            model.Dus = model.AdherentId == null ? [] : await _paiements.ListerDusAsync(model.AdherentId.Value);
        }
    }
}
