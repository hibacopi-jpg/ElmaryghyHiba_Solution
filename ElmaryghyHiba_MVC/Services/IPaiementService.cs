using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IPaiementService
    {
        /// <summary>EG10 et EG12 : impayés, historique filtré et total.</summary>
        Task<PaiementsIndexViewModel> ListerAsync(string? q, string? mois, ModePaiement? mode, int? nombre, int? nombreImpayes);

        /// <summary>RG08 : tout ce que doivent les adhérents actifs.</summary>
        Task<List<DuViewModel>> ListerImpayesAsync();

        /// <summary>Ce que doit une personne : inscription, puis abonnements non réglés.</summary>
        Task<List<DuViewModel>> ListerDusAsync(int adherentId);

        Task<ResultatOperation> EnregistrerAsync(PaiementViewModel model);
        Task<Paiement?> TrouverAsync(int id);

        /// <summary>RG07 : un paiement est annulé avec une raison, jamais supprimé.</summary>
        Task<ResultatOperation> AnnulerAsync(int id, string motif);

        /// <summary>EG20 : fichier lisible par Excel, avec les mêmes filtres que la page.</summary>
        Task<byte[]> ExporterCsvAsync(string? q, string? mois, ModePaiement? mode);
    }
}
