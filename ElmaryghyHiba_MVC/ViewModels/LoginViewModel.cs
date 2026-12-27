using System.ComponentModel.DataAnnotations;

namespace ElmaryghyHiba_MVC.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Saisissez votre téléphone ou votre e-mail.")]
        [Display(Name = "Téléphone (adhérent) ou e-mail (gérant)")]
        public string Identifiant { get; set; } = string.Empty;

        [Required(ErrorMessage = "Saisissez votre mot de passe.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = string.Empty;

        [Display(Name = "Rester connecté")]
        public bool ResterConnecte { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
