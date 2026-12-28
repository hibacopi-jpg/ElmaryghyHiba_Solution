using System.ComponentModel.DataAnnotations;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>Formulaire d'un abonnement. La date de fin et le prix ne sont pas envoyés : le serveur les calcule.</summary>
    public class AbonnementViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Choisissez un adhérent.")]
        [Display(Name = "Adhérent")]
        public int? AdherentId { get; set; }

        [Required(ErrorMessage = "Choisissez une durée.")]
        [Display(Name = "Durée")]
        public int? TypeAbonnementId { get; set; }

        [Required(ErrorMessage = "Choisissez une formule.")]
        [EnumDataType(typeof(Formule), ErrorMessage = "Choisissez une formule.")]
        [Display(Name = "Formule")]
        public Formule? Formule { get; set; }

        [Required(ErrorMessage = "Choisissez une date de début.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime? DateDebut { get; set; }

        /// <summary>Vrai si le formulaire est ouvert pour une personne précise : on ne peut pas en changer.</summary>
        public bool AdherentFixe { get; set; }

        // Affichage seulement
        public string? NomAdherent { get; set; }
        public List<Adherent> Adherents { get; set; } = new();
        public List<TypeAbonnement> Types { get; set; } = new();
        public CalculAbonnement? Calcul { get; set; }
    }

    /// <summary>Date de fin et prix calculés par le serveur. Debut : premier jour libre de la personne.</summary>
    public record CalculAbonnement(DateTime? Debut, DateTime? Fin, decimal Prix);

    public class AbonnementsIndexViewModel
    {
        public string? Q { get; set; }

        /// <summary>actif, attente, suspendu, expire, bientot (fin dans 7 jours) ou vide.</summary>
        public string? Statut { get; set; }
        public int? Type { get; set; }
        public DateTime Jour { get; set; }
        public int JoursProcheExpiration { get; set; }
        public List<TypeAbonnement> Types { get; set; } = new();
        public List<Abonnement> Lignes { get; set; } = new();
        public SuiteViewModel Suite { get; set; } = new();
    }
}
