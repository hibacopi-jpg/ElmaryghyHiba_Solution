using ElmaryghyHiba_MVC.Services;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EC01 : le client active son compte en 3 étapes (téléphone, code OTP, mot de passe)
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ActivationController : Controller
    {
        // Preuve que l'étape 2 est réussie. TempData est stocké dans un cookie chiffré par le serveur.
        private const string OtpVerifie = "OtpVerifie";
        private const string CodeSimule = "CodeSimule";

        private readonly IActivationService _activation;
        private readonly IOtpService _otp;

        public ActivationController(IActivationService activation, IOtpService otp)
        {
            _activation = activation;
            _otp = otp;
        }

        // ---------- Étape 1 : le lien du QR Code ouvre cette page ----------
        [HttpGet]
        public async Task<IActionResult> Index(string? jeton) =>
            await _activation.TrouverValideAsync(jeton) == null
                ? View("LienInvalide")
                : View(new ActivationTelephoneViewModel { Jeton = jeton! });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ActivationTelephoneViewModel model)
        {
            var token = await _activation.TrouverValideAsync(model.Jeton);
            if (token == null)
            {
                return View("LienInvalide");
            }

            // RG13 : le numéro doit être celui de la fiche
            if (ModelState.IsValid && token.Adherent!.Telephone != Affichage.NormaliserTelephone(model.Telephone))
            {
                ModelState.AddModelError(nameof(model.Telephone), "Ce numéro ne correspond pas à votre fiche.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData[CodeSimule] = await _otp.EnvoyerAsync(token.Id.ToString(), token.Adherent!.Telephone);
            return RedirectToAction(nameof(Otp), new { jeton = model.Jeton });
        }

        // ---------- Étape 2 : code OTP ----------
        [HttpGet]
        public async Task<IActionResult> Otp(string? jeton)
        {
            if (await _activation.TrouverValideAsync(jeton) == null)
            {
                return View("LienInvalide");
            }
            ViewData["CodeSimule"] = TempData.Peek(CodeSimule);
            return View(new ActivationOtpViewModel { Jeton = jeton! });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Otp(ActivationOtpViewModel model)
        {
            var token = await _activation.TrouverValideAsync(model.Jeton);
            if (token == null)
            {
                return View("LienInvalide");
            }

            if (ModelState.IsValid)
            {
                switch (_otp.Verifier(token.Id.ToString(), model.Code))
                {
                    case ResultatOtp.Valide:
                        TempData.Remove(CodeSimule);
                        TempData[OtpVerifie] = token.Id;
                        return RedirectToAction(nameof(MotDePasse), new { jeton = model.Jeton });
                    case ResultatOtp.Incorrect:
                        ModelState.AddModelError(nameof(model.Code), "Code incorrect.");
                        break;
                    case ResultatOtp.Expire:
                        TempData.Remove(CodeSimule);
                        ModelState.AddModelError(nameof(model.Code), "Ce code a expiré. Demandez un nouveau code.");
                        break;
                    case ResultatOtp.Bloque:
                        TempData.Remove(CodeSimule);
                        ModelState.AddModelError(nameof(model.Code),
                            "Activation bloquée après 3 essais. Demandez un nouveau code.");
                        break;
                }
            }

            ViewData["CodeSimule"] = TempData.Peek(CodeSimule);
            return View(model);
        }

        // ---------- Étape 3 : mot de passe ----------
        [HttpGet]
        public async Task<IActionResult> MotDePasse(string? jeton)
        {
            var token = await _activation.TrouverValideAsync(jeton);
            if (token == null)
            {
                return View("LienInvalide");
            }
            return EstVerifie(token.Id)
                ? View(new ActivationMotDePasseViewModel { Jeton = jeton! })
                : RedirectToAction(nameof(Index), new { jeton });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MotDePasse(ActivationMotDePasseViewModel model)
        {
            var token = await _activation.TrouverValideAsync(model.Jeton);
            if (token == null)
            {
                return View("LienInvalide");
            }
            if (!EstVerifie(token.Id))
            {
                return RedirectToAction(nameof(Index), new { jeton = model.Jeton });
            }

            if (ModelState.IsValid)
            {
                var resultat = await _activation.ActiverAsync(model.Jeton, model.MotDePasse);
                if (resultat.Succes)
                {
                    TempData.Remove(OtpVerifie);
                    TempData["Message"] = resultat.Message;
                    return RedirectToAction("Connexion", "Account");
                }
                ModelState.AddModelError(string.Empty, resultat.Message);
            }
            return View(model);
        }

        private bool EstVerifie(int tokenId) => TempData.Peek(OtpVerifie) is int id && id == tokenId;
    }
}
