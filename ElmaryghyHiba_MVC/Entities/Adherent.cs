using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Entities
{
    public class Adherent
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string? Email { get; set; }

        /// <summary>Femme ou homme. Vide seulement pour une fiche créée avant l'ajout de cette colonne.</summary>
        public Genre? Genre { get; set; }
        public DateTime DateInscription { get; set; } = DateTime.UtcNow;
        public bool EstActif { get; set; } = true;

        /// <summary>Compte de connexion : vide tant que l'adhérent n'a pas activé son compte.</summary>
        public string? UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        public ICollection<Abonnement> Abonnements { get; set; } = new List<Abonnement>();
        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
        public ICollection<Acces> HistoriqueAcces { get; set; } = new List<Acces>();
        public ICollection<TokenActivation> TokensActivation { get; set; } = new List<TokenActivation>();
        public ICollection<QrCodePersonnel> QrCodes { get; set; } = new List<QrCodePersonnel>();
    }

}