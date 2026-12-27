using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    [Authorize(Roles = Roles.Gerant)]
    public class AdherentsController : Controller
    {
        private readonly IAdherentService _adherents;
        private readonly IQrCodeService _qrCodes;
        private readonly IActivationService _activation;
        private readonly IConfiguration _configuration;

        public AdherentsController(IAdherentService adherents, IQrCodeService qrCodes,
            IActivationService activation, IConfiguration configuration)
        {
            _activation = activation;
            _configuration = configuration;
            _qrCodes = qrCodes;
            _adherents = adherents;
        }

        // Liste + recherche par nom, prénom ou téléphone (EG06)
        public async Task<IActionResult> Index(string? recherche)
        {
            ViewData["Recherche"] = recherche;
            return View(await _adherents.RechercherAsync(recherche));
        }

        // Fiche complète de l'adhérent
        public async Task<IActionResult> Details(int id)
        {
            var adherent = await _adherents.TrouverFicheAsync(id);
            return adherent == null ? NotFound() : View(adherent);
        }

        // ---------- Ajouter (EG03) ----------
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdherentCreateViewModel model)
        {
            await VerifierTelephoneAsync(model.Telephone);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var adherent = await _adherents.CreerAsync(model);

            TempData["Message"] = "Adhérent ajouté avec succès.";
            return await PreparerActivationAsync(adherent.Id);
        }

        // ---------- Modifier (EG04) ----------
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var adherent = await _adherents.TrouverAsync(id);
            if (adherent == null)
            {
                return NotFound();
            }

            return View(new AdherentEditViewModel
            {
                Id = adherent.Id,
                Nom = adherent.Nom,
                Prenom = adherent.Prenom,
                Telephone = adherent.Telephone,
                Email = adherent.Email
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdherentEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            await VerifierTelephoneAsync(model.Telephone, id);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!await _adherents.ModifierAsync(model))
            {
                return NotFound();
            }

            TempData["Message"] = "Adhérent modifié avec succès.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // ---------- Désactiver / Réactiver (EG05, RG14 : jamais de suppression) ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangerStatut(int id)
        {
            var adherent = await _adherents.ChangerStatutAsync(id);
            if (adherent == null)
            {
                return NotFound();
            }

            TempData["Message"] = adherent.EstActif ? "Adhérent réactivé." : "Adhérent désactivé.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- QR Code d'activation (EG13) ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> GenererActivation(int id) => PreparerActivationAsync(id);

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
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

        private async Task<IActionResult> PreparerActivationAsync(int id)
        {
            var jeton = await _activation.GenererJetonAsync(id);
            if (jeton == null)
            {
                TempData["Erreur"] = "Activation impossible : compte déjà activé ou adhérent désactivé.";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["ActivationAdherent"] = id;
            TempData["ActivationJeton"] = jeton;
            return RedirectToAction(nameof(QrActivation), new { id });
        }

        // ---------- QR Code personnel (EG19) ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RevoquerQr(int id)
        {
            await _qrCodes.RevoquerAsync(id);
            TempData["Message"] = "QR Code révoqué. Il sera refusé au prochain scan.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegenererQr(int id)
        {
            var adherent = await _adherents.TrouverAsync(id);
            if (adherent?.UtilisateurId == null)
            {
                TempData["Erreur"] = "L'adhérent doit d'abord activer son compte.";
            }
            else
            {
                await _qrCodes.CreerQrPersonnelAsync(id);
                TempData["Message"] = "Nouveau QR Code créé. L'adhérent le verra dans son espace.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // RG02 : téléphone unique (sauf pour l'adhérent lui-même)
        private async Task VerifierTelephoneAsync(string telephone, int? saufId = null)
        {
            if (await _adherents.TelephoneExisteAsync(telephone, saufId))
            {
                ModelState.AddModelError(nameof(AdherentCreateViewModel.Telephone),
                    "Ce numéro de téléphone est déjà utilisé.");
            }
        }
    }
}
