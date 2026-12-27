using System.ComponentModel.DataAnnotations;

namespace ElmaryghyHiba_MVC.ViewModels
{
    public class AdherentCreateViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [RegularExpression(@"^0[5-7][0-9]{8}$",
            ErrorMessage = "Numéro invalide (exemple : 0612345678).")]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
        [Display(Name = "E-mail (facultatif)")]
        public string? Email { get; set; }
    }
}