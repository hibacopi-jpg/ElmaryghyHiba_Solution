using System.ComponentModel.DataAnnotations;

namespace ElmaryghyHiba_MVC.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Écrivez votre téléphone ou votre e-mail.")]
        [Display(Name = "Téléphone ou e-mail")]
        public string Identifiant { get; set; } = string.Empty;

        [Required(ErrorMessage = "Écrivez votre mot de passe.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = string.Empty;

        /// <summary>Page demandée avant la connexion.</summary>
        public string? ReturnUrl { get; set; }
    }
}
