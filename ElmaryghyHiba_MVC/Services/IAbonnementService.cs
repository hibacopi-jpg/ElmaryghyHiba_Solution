using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IAbonnementService
    {
        /// <summary>Durée de l'alerte « proche expiration » (7 jours par défaut).</summary>
        int JoursProcheExpiration { get; }

        /// <summary>EG11 : filtre = actifs, attente, suspendus, expires, proches ou vide (tous).</summary>
        Task<List<Abonnement>> ListerAsync(string? filtre = null, string? recherche = null);
        Task<Abonnement?> TrouverAsync(int id);
        Task<ResultatOperation> EnregistrerAsync(AbonnementViewModel model);
        Task<ResultatOperation> SuspendreAsync(int id);
        Task<ResultatOperation> ReactiverAsync(int id);
    }
}
