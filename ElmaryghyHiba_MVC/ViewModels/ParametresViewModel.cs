using System.ComponentModel.DataAnnotations;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>Formulaire de la page Paramètres : prix, horaires et coordonnées.</summary>
    public class ParametresViewModel
    {
        public const string MessagePrix = "Écrivez un prix en dirhams, sans virgule.";

        /// <summary>Un prix par type d'abonnement (mensuel, trimestriel...).</summary>
        public List<TarifViewModel> Tarifs { get; set; } = new();

        [Required(ErrorMessage = MessagePrix)]
        [Range(0, 100000, ErrorMessage = MessagePrix)]
        [Display(Name = "Taekwondo, par mois (DH)")]
        public int? Taekwondo { get; set; }

        [Required(ErrorMessage = MessagePrix)]
        [Range(0, 100000, ErrorMessage = MessagePrix)]
        [Display(Name = "Inscription + assurance (DH)")]
        public int? Inscription { get; set; }

        /// <summary>Les 7 jours, de lundi à dimanche.</summary>
        public List<HoraireViewModel> Horaires { get; set; } = new();

        [Required(ErrorMessage = "Écrivez un numéro de 10 chiffres (05, 06 ou 07).")]
        [RegularExpression(@"^\s*(0|(\+|00)?212)([\s.\-()]*)[5-7]([\s.\-()]*[0-9]){8}\s*$",
            ErrorMessage = "Écrivez un numéro de 10 chiffres (05, 06 ou 07).")]
        [Display(Name = "Téléphone et WhatsApp")]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Écrivez l'adresse de la salle.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Écrivez l'adresse de la salle.")]
        [Display(Name = "Adresse")]
        public string Adresse { get; set; } = string.Empty;
    }

    public class TarifViewModel
    {
        public int TypeId { get; set; }

        /// <summary>Affichage seulement.</summary>
        public string? Libelle { get; set; }

        [Required(ErrorMessage = ParametresViewModel.MessagePrix)]
        [Range(0, 100000, ErrorMessage = ParametresViewModel.MessagePrix)]
        public int? Prix { get; set; }
    }

    public class HoraireViewModel : IValidatableObject
    {
        [Range(0, 6)]
        public int Jour { get; set; }

        [EnumDataType(typeof(PublicJour))]
        public PublicJour Public { get; set; }

        [Range(0, 24)]
        public int Ouvre { get; set; }

        [Range(0, 24)]
        public int Ferme { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext contexte)
        {
            if (Public != PublicJour.Ferme && Ouvre >= Ferme)
            {
                yield return new ValidationResult(
                    $"{Affichage.Jours[Jour]} : la fermeture doit être après l'ouverture.", [nameof(Ferme)]);
            }
        }
    }
}
