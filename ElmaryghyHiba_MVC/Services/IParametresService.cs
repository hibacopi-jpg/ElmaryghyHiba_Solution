using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IParametresService
    {
        /// <summary>Coordonnées, prix et horaires de la salle, lus dans la base.</summary>
        Task<SalleViewModel> LireAsync();

        /// <summary>« Ouvert maintenant – journée femmes » ou « Fermé – ouvre demain à 7 h, journée hommes ».</summary>
        Task<StatutSalle> StatutDuJourAsync();
    }
}
