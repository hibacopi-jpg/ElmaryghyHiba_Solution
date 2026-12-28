using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IAccesService
    {
        /// <summary>EG14 : contrôle à partir du code lu ou écrit. momentSimule sert seulement à la démonstration.</summary>
        Task<ResultatControleViewModel> ControlerCodeAsync(string? code, string typeControle, DateTime? momentSimule = null);

        /// <summary>EG15 : même contrôle pour une personne trouvée par son nom. Null si elle n'existe pas.</summary>
        Task<ResultatControleViewModel?> ControlerAdherentAsync(int adherentId, string typeControle, DateTime? momentSimule = null);

        /// <summary>EG16 : historique, du plus récent au plus ancien.</summary>
        Task<AccesIndexViewModel> ListerAsync(string? q, DateTime? du, DateTime? au, string? resultat, int? nombre);

        /// <summary>Jours et adhérents proposés dans les outils de démonstration du scanner.</summary>
        Task<ScannerViewModel> PreparerScannerAsync();
    }
}
