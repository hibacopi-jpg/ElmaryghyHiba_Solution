using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElmaryghyHiba_MVC.Controllers
{
    // EG15 : contrôle manuel - EG16 : historique des accès
    [Authorize(Roles = Roles.Gerant)]
    public class AccesController : GerantController
    {
        private readonly IAccesService _acces;

        public AccesController(IAccesService acces)
        {
            _acces = acces;
        }

        public async Task<IActionResult> Index(string? q, DateTime? du, DateTime? au, string? resultat, int? nombre) =>
            View(await _acces.ListerAsync(q, du, au, resultat, nombre));

        /// <summary>Même contrôle que le scan, lancé depuis la fiche d'une personne sans téléphone.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Manuel(int id)
        {
            var resultat = await _acces.ControlerAdherentAsync(id, TypesControle.Manuel);
            if (resultat == null)
            {
                return NotFound();
            }
            return Request.EstAjax()
                ? Json(new { verdict = resultat })
                : Ouvrir(ResultatOperation.Ok(resultat.Autorise ? "Accès autorisé." : $"Accès refusé : {resultat.Motif}."),
                    Url.Action("Details", "Adherents", new { id })!);
        }
    }
}
