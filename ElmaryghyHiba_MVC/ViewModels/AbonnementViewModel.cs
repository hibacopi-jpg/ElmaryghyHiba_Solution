using System.ComponentModel.DataAnnotations;
using ElmaryghyHiba_MVC.Entities;

namespace ElmaryghyHiba_MVC.ViewModels
{
    public class AbonnementViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Choisissez un adhérent.")]
        [Display(Name = "Adhérent")]
        public int? AdherentId { get; set; }

        [Required(ErrorMessage = "Choisissez un type d'abonnement.")]
        [Display(Name = "Type d'abonnement")]
        public int? TypeAbonnementId { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime? DateDebut { get; set; }

        /// <summary>Si elle est vide, le serveur la calcule d'après le type (RG03).</summary>
        [DataType(DataType.Date)]
        [Display(Name = "Date de fin (proposée, modifiable)")]
        public DateTime? DateFin { get; set; }

        /// <summary>S'il est vide, le serveur prend le prix par défaut du type (RG03).</summary>
        [Range(1, 100000, ErrorMessage = "Le prix doit être compris entre 1 et 100 000 DH.")]
        [Display(Name = "Prix en DH (proposé, modifiable)")]
        public decimal? Prix { get; set; }

        // Listes pour les menus déroulants
        public List<Adherent> Adherents { get; set; } = new();
        public List<TypeAbonnement> Types { get; set; } = new();
    }
}
