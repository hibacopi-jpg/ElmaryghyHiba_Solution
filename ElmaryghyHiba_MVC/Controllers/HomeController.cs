using ElmaryghyHiba_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ElmaryghyHiba_MVC.Controllers
{
    public class HomeController : Controller
    {
        // Page d'accueil : envoie chaque personne vers son espace
        public IActionResult Index()
        {
            if (User.IsInRole(Roles.Gerant))
            {
                return RedirectToAction("Index", "Dashboard");
            }
            if (User.IsInRole(Roles.Adherent))
            {
                return RedirectToAction("Index", "EspaceClient");
            }
            return RedirectToAction("Login", "Account");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
