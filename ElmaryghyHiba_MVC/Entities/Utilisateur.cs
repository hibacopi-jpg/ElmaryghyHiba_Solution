using Microsoft.AspNetCore.Identity;

namespace ElmaryghyHiba_MVC.Entities
{
    /// <summary>
    /// Compte de connexion (table AspNetUsers d'Identity).
    /// UserName = e-mail pour le gérant, numéro de téléphone pour un adhérent.
    /// </summary>
    public class Utilisateur : IdentityUser
    {
        public Adherent? Adherent { get; set; }
    }
}
