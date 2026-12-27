using System.ComponentModel.DataAnnotations;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.ViewModels
{
    public class PaiementViewModel
    {
        public int AbonnementId { get; set; }

        [Required(ErrorMessage = "Le montant est obligatoire.")]
        [Range(1, 100000, ErrorMessage = "Le montant doit être compris entre 1 et 100 000 DH.")]
        [Display(Name = "Montant (DH)")]
        public decimal? Montant { get; set; }

        [Required(ErrorMessage = "La date du paiement est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date du paiement")]
        public DateTime? DatePaiement { get; set; }

        [Required(ErrorMessage = "Le début de la période est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "Période payée : du")]
        public DateTime? PeriodeDebut { get; set; }

        [Required(ErrorMessage = "La fin de la période est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "au")]
        public DateTime? PeriodeFin { get; set; }

        [Required(ErrorMessage = "Choisissez un mode de paiement.")]
        [Display(Name = "Mode de paiement")]
        public ModePaiement? ModePaiement { get; set; }

        /// <summary>Abonnement concerné, pour l'affichage.</summary>
        public Abonnement? Abonnement { get; set; }
    }
}
