using System.ComponentModel.DataAnnotations;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>Étape 1 : le client confirme son numéro.</summary>
    public class ActivationTelephoneViewModel
    {
        [Required]
        public string Jeton { get; set; } = string.Empty;

        [Required(ErrorMessage = "Saisissez votre numéro de téléphone.")]
        [Display(Name = "Votre numéro de téléphone")]
        public string Telephone { get; set; } = string.Empty;
    }

    /// <summary>Étape 2 : le client saisit le code reçu.</summary>
    public class ActivationOtpViewModel
    {
        [Required]
        public string Jeton { get; set; } = string.Empty;

        [Required(ErrorMessage = "Saisissez le code reçu.")]
        [RegularExpression("^[0-9]{6}$", ErrorMessage = "Le code comporte 6 chiffres.")]
        [Display(Name = "Code de vérification")]
        public string Code { get; set; } = string.Empty;
    }

    /// <summary>Étape 3 : le client choisit son mot de passe.</summary>
    public class ActivationMotDePasseViewModel
    {
        [Required]
        public string Jeton { get; set; } = string.Empty;

        [Required(ErrorMessage = "Choisissez un mot de passe.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "8 caractères minimum.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe (8 caractères, avec une minuscule et un chiffre)")]
        public string MotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirmez le mot de passe.")]
        [Compare(nameof(MotDePasse), ErrorMessage = "Les deux mots de passe sont différents.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmez le mot de passe")]
        public string Confirmation { get; set; } = string.Empty;
    }

    /// <summary>Page du gérant qui affiche le QR d'activation.</summary>
    public class QrActivationViewModel
    {
        public int AdherentId { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public string? Lien { get; set; }
        public string? Image { get; set; }
    }
}
