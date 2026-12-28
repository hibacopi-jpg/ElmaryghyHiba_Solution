using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IAbonnementService
    {
        /// <summary>Durée de l'alerte « proche expiration » (7 jours par défaut).</summary>
        int JoursProcheExpiration { get; }

        /// <summary>EG11 : statut = actif, bientot, expire, attente, suspendu ou vide (tous).</summary>
        Task<AbonnementsIndexViewModel> ListerAsync(string? q, string? statut, int? type, int? nombre);

        /// <summary>Formulaire prérempli : nouveau, nouveau pour une personne, ou modification (id). Null si introuvable.</summary>
        Task<AbonnementViewModel?> PreparerAsync(int? adherentId, int? id);

        /// <summary>Remplit les listes et le calcul d'un formulaire déjà saisi.</summary>
        Task CompleterAsync(AbonnementViewModel model);

        /// <summary>RG03 : date de fin et prix. Si debut est vide, propose le premier jour libre de la personne.</summary>
        Task<CalculAbonnement> CalculerAsync(int? adherentId, int typeId, Formule formule, DateTime? debut);

        Task<ResultatOperation> EnregistrerAsync(AbonnementViewModel model);

        /// <summary>Suspend l'abonnement, ou lève la suspension.</summary>
        Task<ResultatOperation> ChangerSuspensionAsync(int id);
    }
}
