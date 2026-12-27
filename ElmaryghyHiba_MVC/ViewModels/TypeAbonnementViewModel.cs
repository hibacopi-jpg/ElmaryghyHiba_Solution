using System.ComponentModel.DataAnnotations;
using ElmaryghyHiba_MVC.Entities;

namespace ElmaryghyHiba_MVC.ViewModels
{
    public class TypeAbonnementViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        [Display(Name = "Nom du type")]
        public string Libelle { get; set; } = string.Empty;

        [Required(ErrorMessage = "La durée est obligatoire.")]
        [Range(1, 60, ErrorMessage = "La durée doit être comprise entre 1 et 60 mois.")]
        [Display(Name = "Durée (en mois)")]
        public int? DureeMois { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire.")]
        [Range(1, 100000, ErrorMessage = "Le prix doit être compris entre 1 et 100 000 DH.")]
        [Display(Name = "Prix par défaut (DH)")]
        public decimal? PrixDefaut { get; set; }

        /// <summary>Activités cochées (relation N-N).</summary>
        public List<int> ActiviteIds { get; set; } = new();

        /// <summary>Toutes les activités, pour afficher les cases à cocher.</summary>
        public List<Activite> ActivitesDisponibles { get; set; } = new();
    }
}
