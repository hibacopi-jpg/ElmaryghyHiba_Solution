using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG03 à EG06 : adhérents - EG13 : QR d'activation - EG19 : régénérer le QR personnel
    [Authorize(Roles = Roles.Gerant)]
    public class AdherentsController : GerantController
    {
        private readonly IAdherentService _adherents;
        private readonly IQrCodeService _qrCodes;
        private readonly IActivationService _activation;
        private readonly IConfiguration _configuration;

        public AdherentsController(IAdherentService adherents, IQrCodeService qrCodes,
            IActivationService activation, IConfiguration configuration)
        {
            _adherents = adherents;
            _qrCodes = qrCodes;
            _activation = activation;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index(string? q, Situation? statut, Genre? genre, int? nombre) =>
            View(await _adherents.ListerAsync(q, statut, genre, nombre));

        public async Task<IActionResult> Details(int id, int? paiements, int? acces)
        {
            var fiche = await _adherents.LireFicheAsync(id, paiements, acces);
            if (fiche == null)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return View("Introuvable");
            }
            return View(fiche);
        }

        // ---------- Ajouter et modifier : même formulaire ----------

        [HttpGet]
        public IActionResult Create() => View("Formulaire", new AdherentViewModel());

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var adherent = await _adherents.TrouverAsync(id);
            return adherent == null
                ? NotFound()
                : View("Formulaire", new AdherentViewModel
                {
                    Id = adherent.Id,
                    Prenom = adherent.Prenom,
                    Nom = adherent.Nom,
                    Telephone = Affichage.Telephone(adherent.Telephone),
                    Genre = adherent.Genre
                });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enregistrer(AdherentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultat = await _adherents.EnregistrerAsync(model);
                if (resultat.Succes)
                {
                    var fiche = Url.Action(nameof(Details), new { id = resultat.Id })!;
                    return model.Id == 0 ? Ouvrir(resultat, fiche) : Terminer(resultat, fiche);
                }
                AjouterErreur(resultat);
            }
            return View("Formulaire", model);
        }

        // ---------- Désactiver / Réactiver (EG05, RG14 : jamais de suppression) ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangerStatut(int id) =>
            Terminer(await _adherents.ChangerStatutAsync(id), Url.Action(nameof(Details), new { id })!);

        // ---------- QR Code personnel ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegenererQr(int id)
        {
            if (await _adherents.TrouverAsync(id) == null)
            {
                return NotFound();
            }
            await _qrCodes.CreerQrPersonnelAsync(id);
            return Terminer(ResultatOperation.Ok("Nouveau QR Code créé."), Url.Action(nameof(Details), new { id })!);
        }

        // ---------- QR Code d'activation : l'adhérent choisit son mot de passe (EG13) ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenererActivation(int id)
        {
            var jeton = await _activation.GenererJetonAsync(id);
            if (jeton == null)
            {
                return Terminer(ResultatOperation.Echec("Activation impossible : compte déjà activé ou adhérent désactivé."),
                    Url.Action(nameof(Details), new { id })!);
            }
            TempData["ActivationAdherent"] = id;
            TempData["ActivationJeton"] = jeton;
            return Ouvrir(ResultatOperation.Ok("QR d'activation créé."), Url.Action(nameof(QrActivation), new { id })!);
        }

        [HttpGet]
        public async Task<IActionResult> QrActivation(int id)
        {
            var adherent = await _adherents.TrouverAsync(id);
            if (adherent == null)
            {
                return NotFound();
            }

            // Le jeton n'est connu qu'au moment de sa création (la base ne garde que son empreinte)
            string? lien = null;
            if (TempData.Peek("ActivationAdherent") is int adherentId && adherentId == id
                && TempData.Peek("ActivationJeton") is string jeton
                && await _activation.TrouverValideAsync(jeton) != null)
            {
                // UrlPublique sert si le téléphone doit passer par l'adresse réseau de l'ordinateur
                var adresse = _configuration["GymManager:UrlPublique"];
                if (string.IsNullOrWhiteSpace(adresse))
                {
                    adresse = $"{Request.Scheme}://{Request.Host}";
                }
                lien = adresse.TrimEnd('/') + Url.Action("Index", "Activation", new { jeton });
            }

            return View(new QrActivationViewModel
            {
                AdherentId = id,
                NomComplet = $"{adherent.Prenom} {adherent.Nom}",
                Lien = lien,
                Image = lien == null ? null : _qrCodes.GenererImage(lien)
            });
        }
    }
}
