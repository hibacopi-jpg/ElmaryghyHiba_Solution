using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IAdherentService
    {
        /// <summary>EG06 : recherche par nom ou téléphone, avec filtres.</summary>
        Task<AdherentsIndexViewModel> ListerAsync(string? q, Situation? statut, Genre? genre, int? nombre);

        /// <summary>Adhérents actifs, par ordre alphabétique, pour les menus déroulants.</summary>
        Task<List<Adherent>> ListerActifsAsync();
        Task<Adherent?> TrouverAsync(int id);

        /// <summary>Fiche complète : abonnement, paiements, contrôles et QR Code. Null si elle n'existe pas.</summary>
        Task<FicheAdherentViewModel?> LireFicheAsync(int id, int? nombrePaiements = null, int? nombreAcces = null, int pas = 8);

        /// <summary>Numéro de la fiche liée à un compte de connexion, ou null si elle est désactivée.</summary>
        Task<int?> TrouverIdParUtilisateurAsync(string utilisateurId);

        /// <summary>EG03 et EG04 : ajoute (Id = 0) ou modifie.</summary>
        Task<ResultatOperation> EnregistrerAsync(AdherentViewModel model);

        /// <summary>RG14 : désactive ou réactive, ne supprime jamais.</summary>
        Task<ResultatOperation> ChangerStatutAsync(int id);
    }
}
