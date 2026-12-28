using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IParametresService
    {
        /// <summary>Coordonnées, prix et horaires de la salle, lus dans la base.</summary>
        Task<SalleViewModel> LireAsync();

        /// <summary>Les réglages actuels, prêts à être modifiés dans le formulaire.</summary>
        Task<ParametresViewModel> LireFormulaireAsync();

        /// <summary>Enregistre les réglages. Le site public les affiche aussitôt.</summary>
        Task<ResultatOperation> EnregistrerAsync(ParametresViewModel model);

        /// <summary>« Ouvert maintenant – journée femmes » ou « Fermé – ouvre demain à 7 h, journée hommes ».</summary>
        Task<StatutSalle> StatutDuJourAsync();
    }
}
