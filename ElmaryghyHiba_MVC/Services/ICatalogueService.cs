using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    /// <summary>Types d'abonnement (EG07) et activités (EG17).</summary>
    public interface ICatalogueService
    {
        Task<List<TypeAbonnement>> ListerTypesAsync();
        Task<TypeAbonnement?> TrouverTypeAsync(int id);
        Task<ResultatOperation> EnregistrerTypeAsync(TypeAbonnementViewModel model);
        Task<ResultatOperation> SupprimerTypeAsync(int id);

        Task<List<Activite>> ListerActivitesAsync();
        Task<Activite?> TrouverActiviteAsync(int id);
        Task<ResultatOperation> EnregistrerActiviteAsync(ActiviteViewModel model);
        Task<ResultatOperation> SupprimerActiviteAsync(int id);
    }
}
