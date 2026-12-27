using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IActivationService
    {
        /// <summary>EG13 : crée un jeton de 48 h et invalide les anciens. Null si le compte est déjà activé.</summary>
        Task<string?> GenererJetonAsync(int adherentId);

        /// <summary>Renvoie le jeton s'il est connu, non utilisé et non expiré ; sinon null.</summary>
        Task<TokenActivation?> TrouverValideAsync(string? jeton);

        /// <summary>EC01 : crée le compte, invalide le jeton et crée le QR personnel.</summary>
        Task<ResultatOperation> ActiverAsync(string jeton, string motDePasse);
    }
}
