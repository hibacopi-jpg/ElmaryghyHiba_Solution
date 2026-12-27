using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IPaiementService
    {
        /// <summary>Formulaire prérempli : reste à payer et période non couverte.</summary>
        Task<PaiementViewModel?> PreparerAsync(int abonnementId);
        Task<ResultatOperation> EnregistrerAsync(PaiementViewModel model);

        /// <summary>RG07 : un paiement est annulé, jamais supprimé.</summary>
        Task<ResultatOperation> AnnulerAsync(int id);

        Task<List<Paiement>> ListerAsync(string? recherche, DateTime? du, DateTime? au);

        /// <summary>RG08 : abonnements en cours dont le jour n'est pas payé.</summary>
        Task<List<Abonnement>> ListerImpayesAsync();

        /// <summary>EG20 : export CSV lisible par Excel.</summary>
        Task<byte[]> ExporterCsvAsync(string? recherche, DateTime? du, DateTime? au);
    }
}
