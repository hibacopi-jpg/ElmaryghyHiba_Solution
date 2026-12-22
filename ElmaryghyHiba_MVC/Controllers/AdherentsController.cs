using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Controllers
{
    public class AdherentsController : Controller
    {
        private readonly GymDbContext _context;

        public AdherentsController(GymDbContext context)
        {
            _context = context;
        }

        // Liste des adhérents
        public async Task<IActionResult> Index()
        {
            var adherents = await _context.Adherents
                .OrderBy(a => a.Nom)
                .ToListAsync();
            return View(adherents);
        }

        // Afficher le formulaire vide
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Recevoir le formulaire rempli
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdherentCreateViewModel model)
        {
            // RG02 : téléphone unique
            if (await _context.Adherents.AnyAsync(a => a.Telephone == model.Telephone))
            {
                ModelState.AddModelError(nameof(model.Telephone),
                    "Ce numéro de téléphone est déjà utilisé.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var adherent = new Adherent
            {
                Nom = model.Nom.Trim(),
                Prenom = model.Prenom.Trim(),
                Telephone = model.Telephone,
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                DateInscription = DateTime.UtcNow,
                EstActif = true
            };

            _context.Adherents.Add(adherent);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Adhérent ajouté avec succès.";
            return RedirectToAction(nameof(Index));
        }
    }
}