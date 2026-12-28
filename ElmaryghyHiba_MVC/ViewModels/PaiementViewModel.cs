using System.ComponentModel.DataAnnotations;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.ViewModels
{
    public class PaiementViewModel
    {
        [Required(ErrorMessage = "Choisissez un adhérent.")]
        [Display(Name = "Adhérent")]
        public int? AdherentId { get; set; }

        /// <summary>« inscription » ou le numéro de l'abonnement payé.</summary>
        [Required(ErrorMessage = "Choisissez ce qui est payé.")]
        [Display(Name = "Payé pour")]
        public string? Objet { get; set; }

        [Required(ErrorMessage = "Écrivez un montant en dirhams, sans virgule.")]
        [Range(1, 100000, ErrorMessage = "Écrivez un montant en dirhams, sans virgule.")]
        [Display(Name = "Montant (DH)")]
        public int? Montant { get; set; }

        [Required(ErrorMessage = "Choisissez la date du paiement.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Choisissez espèces ou carte.")]
        [EnumDataType(typeof(ModePaiement), ErrorMessage = "Choisissez espèces ou carte.")]
        [Display(Name = "Mode de paiement")]
        public ModePaiement? Mode { get; set; }

        // Listes pour l'affichage
        public List<Adherent> Adherents { get; set; } = new();
        public List<DuViewModel> Dus { get; set; } = new();
    }

    /// <summary>Une somme à payer. Cle = « inscription » ou le numéro de l'abonnement.</summary>
    public record DuViewModel(string Cle, int AdherentId, string NomAdherent, string Libelle, decimal Montant);

    public class AnnulationPaiementViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Écrivez la raison de l'annulation.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Écrivez la raison de l'annulation (3 lettres au minimum).")]
        [Display(Name = "Raison de l'annulation")]
        public string Motif { get; set; } = string.Empty;

        public Paiement? Paiement { get; set; }
    }

    public class PaiementsIndexViewModel
    {
        public string? Q { get; set; }

        /// <summary>Mois au format 2026-12.</summary>
        public string? Mois { get; set; }
        public ModePaiement? Mode { get; set; }
        public List<DateTime> MoisDisponibles { get; set; } = new();
        public List<DuViewModel> Impayes { get; set; } = new();
        public SuiteViewModel SuiteImpayes { get; set; } = new();
        public List<Paiement> Lignes { get; set; } = new();
        public SuiteViewModel Suite { get; set; } = new();

        /// <summary>Somme des paiements validés affichés par les filtres.</summary>
        public decimal Total { get; set; }
    }
}
