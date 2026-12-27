using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IAdherentService
    {
        Task<List<Adherent>> RechercherAsync(string? recherche);
        Task<Adherent?> TrouverAsync(int id);

        /// <summary>Fiche complète : abonnements, paiements, derniers accès et QR Codes.</summary>
        Task<Adherent?> TrouverFicheAsync(int id);

        /// <summary>Fiche complète liée à un compte de connexion (Espace Client).</summary>
        Task<Adherent?> TrouverParUtilisateurAsync(string utilisateurId);

        /// <summary>RG02 : vérifie si le téléphone appartient déjà à un autre adhérent.</summary>
        Task<bool> TelephoneExisteAsync(string telephone, int? saufId = null);

        Task<Adherent> CreerAsync(AdherentCreateViewModel model);
        Task<bool> ModifierAsync(AdherentEditViewModel model);

        /// <summary>RG14 : désactive ou réactive, ne supprime jamais.</summary>
        Task<Adherent?> ChangerStatutAsync(int id);
    }
}
