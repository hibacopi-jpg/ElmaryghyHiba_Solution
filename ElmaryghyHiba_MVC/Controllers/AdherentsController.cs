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

        // Liste + recherche par nom, prénom ou téléphone (EG06)
        public async Task<IActionResult> Index(string? recherche)
        {
            var query = _context.Adherents.AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                recherche = recherche.Trim();
                query = query.Where(a => a.Nom.Contains(recherche)
                                      || a.Prenom.Contains(recherche)
                                      || a.Telephone.Contains(recherche));
            }

            ViewData["Recherche"] = recherche;
            var adherents = await query.OrderBy(a => a.Nom).ToListAsync();
            return View(adherents);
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

        // ---------- Modifier (EG04) ----------
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var adherent = await _context.Adherents.FindAsync(id);
            if (adherent == null)
            {
                return NotFound();
            }

            var model = new AdherentEditViewModel
            {
                Id = adherent.Id,
                Nom = adherent.Nom,
                Prenom = adherent.Prenom,
                Telephone = adherent.Telephone,
                Email = adherent.Email
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdherentEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            // RG02 : téléphone unique (sauf pour l'adhérent lui-même)
            if (await _context.Adherents.AnyAsync(a => a.Telephone == model.Telephone && a.Id != id))
            {
                ModelState.AddModelError(nameof(model.Telephone),
                    "Ce numéro de téléphone est déjà utilisé.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var adherent = await _context.Adherents.FindAsync(id);
            if (adherent == null)
            {
                return NotFound();
            }

            adherent.Nom = model.Nom.Trim();
            adherent.Prenom = model.Prenom.Trim();
            adherent.Telephone = model.Telephone;
            adherent.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();

            await _context.SaveChangesAsync();

            TempData["Message"] = "Adhérent modifié avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- Désactiver / Réactiver (EG05, RG14 : jamais de suppression) ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangerStatut(int id)
        {
            var adherent = await _context.Adherents.FindAsync(id);
            if (adherent == null)
            {
                return NotFound();
            }

            adherent.EstActif = !adherent.EstActif;
            await _context.SaveChangesAsync();

            TempData["Message"] = adherent.EstActif
                ? "Adhérent réactivé."
                : "Adhérent désactivé.";
            return RedirectToAction(nameof(Index));
        }
    }
}