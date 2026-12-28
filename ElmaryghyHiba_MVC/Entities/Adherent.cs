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

        // Règles de gestion, sans colonne. Il faut charger Abonnements et leurs Paiements (Include).

        /// <summary>L'abonnement qui contient ce jour, sinon le prochain, sinon le dernier terminé.</summary>
        public Abonnement? AbonnementCourant(DateTime jour) =>
            Abonnements.FirstOrDefault(a => a.ContientLe(jour))
            ?? Abonnements.Where(a => a.DateDebut > jour).MinBy(a => a.DateDebut)
            ?? Abonnements.MaxBy(a => a.DateDebut);

        /// <summary>Statut affiché dans les listes.</summary>
        public Situation SituationAu(DateTime jour)
        {
            if (!EstActif)
            {
                return Situation.Desactive;
            }
            return AbonnementCourant(jour)?.StatutAu(jour) switch
            {
                null => Situation.Aucun,
                StatutAbonnement.Actif => Situation.Actif,
                StatutAbonnement.EnAttentePaiement => Situation.Attente,
                StatutAbonnement.Suspendu => Situation.Suspendu,
                _ => Situation.Expire
            };
        }
    }
}
