using System.ComponentModel.DataAnnotations;

namespace ElmaryghyHiba_MVC.ViewModels
{
    public class ActiviteViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, ErrorMessage = "50 caractères maximum.")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "200 caractères maximum.")]
        [Display(Name = "Description (facultative)")]
        public string? Description { get; set; }
    }
}
