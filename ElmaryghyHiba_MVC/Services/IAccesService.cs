using ElmaryghyHiba_MVC.Entities;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IAccesService
    {
        /// <summary>EG14 : contrôle à partir du jeton lu dans le QR Code.</summary>
        Task<Acces> ControlerParQrAsync(string jeton);

        /// <summary>EG15 : même contrôle, lancé depuis la fiche. Null si l'adhérent n'existe pas.</summary>
        Task<Acces?> ControlerManuellementAsync(int adherentId);

        Task<Acces?> TrouverAsync(int id);

        /// <summary>EG16 : historique, du plus récent au plus ancien.</summary>
        Task<List<Acces>> ListerAsync(DateTime? du, DateTime? au, string? recherche, int maximum);
    }
}
