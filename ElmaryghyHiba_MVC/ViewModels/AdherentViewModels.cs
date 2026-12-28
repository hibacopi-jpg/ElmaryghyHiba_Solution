using System.ComponentModel.DataAnnotations;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>Formulaire d'ajout (Id = 0) et de modification d'un adhérent.</summary>
    public class AdherentViewModel
    {
        private const string MessagePrenom = "Écrivez le prénom (2 lettres au minimum).";
        private const string MessageNom = "Écrivez le nom (2 lettres au minimum).";
        private const string MessageTelephone = "Écrivez un numéro de 10 chiffres qui commence par 06 ou 07.";

        public int Id { get; set; }

        [Required(ErrorMessage = MessagePrenom)]
        [StringLength(60, MinimumLength = 2, ErrorMessage = MessagePrenom)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = MessageNom)]
        [StringLength(60, MinimumLength = 2, ErrorMessage = MessageNom)]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        // Accepte 0612345678, 06 12 34 56 78, +212 6 12 34 56 78...
        [Required(ErrorMessage = MessageTelephone)]
        [RegularExpression(@"^\s*(0|(\+|00)?212)([\s.\-()]*)[67]([\s.\-()]*[0-9]){8}\s*$", ErrorMessage = MessageTelephone)]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Choisissez femme ou homme : cela fixe les jours d'accès.")]
        [Display(Name = "Jours d'accès")]
        public Genre? Genre { get; set; }
    }

    /// <summary>Liste des adhérents avec ses filtres.</summary>
    public class AdherentsIndexViewModel
    {
        public string? Q { get; set; }
        public Situation? Statut { get; set; }
        public Genre? Genre { get; set; }
        public DateTime Jour { get; set; }
        public List<Adherent> Lignes { get; set; } = new();
        public SuiteViewModel Suite { get; set; } = new();
    }

    /// <summary>Fiche complète d'un adhérent. Sert aussi à l'espace adhérent.</summary>
    public class FicheAdherentViewModel
    {
        public Adherent Adherent { get; set; } = new();
        public DateTime Jour { get; set; }

        /// <summary>Abonnement en cours, sinon le prochain, sinon le dernier.</summary>
        public Abonnement? Abonnement { get; set; }
        public Situation Situation { get; set; }

        /// <summary>Ce que la personne doit : inscription et abonnements non réglés.</summary>
        public List<DuViewModel> Dus { get; set; } = new();

        /// <summary>Paiements et contrôles, du plus récent au plus ancien.</summary>
        public List<Paiement> Paiements { get; set; } = new();
        public List<Acces> Acces { get; set; } = new();
        public SuiteViewModel SuitePaiements { get; set; } = new();
        public SuiteViewModel SuiteAcces { get; set; } = new();
        public int EntreesDuMois { get; set; }

        /// <summary>Code et image du QR personnel. Vides s'il n'existe pas ou s'il est illisible sur cet ordinateur.</summary>
        public string? Code { get; set; }
        public string? ImageQr { get; set; }

        public SalleViewModel Salle { get; set; } = new();
        public string NomComplet => $"{Adherent.Prenom} {Adherent.Nom}";

        /// <summary>Les jours réservés aux femmes ou aux hommes, selon la personne.</summary>
        public IEnumerable<HoraireJour> JoursAcces => Salle.Semaine.Where(h =>
            h.Public == (Adherent.Genre == Genre.Femme ? PublicJour.Femmes : PublicJour.Hommes) && Adherent.Genre != null);
        public decimal TotalDu => Dus.Sum(d => d.Montant);
    }

    /// <summary>Bouton « Afficher plus » sous un tableau.</summary>
    public class SuiteViewModel
    {
        public int Total { get; set; }
        public int Affiches { get; set; }

        /// <summary>Nombre de lignes demandé au prochain clic.</summary>
        public int Prochain { get; set; }

        /// <summary>Nom du paramètre dans l'adresse.</summary>
        public string Parametre { get; set; } = "nombre";

        public static SuiteViewModel Creer(int total, int? demande, int pas, string parametre = "nombre")
        {
            var affiches = Math.Max(pas, demande ?? pas);
            return new() { Total = total, Affiches = affiches, Prochain = affiches + pas * 2, Parametre = parametre };
        }
    }
}
