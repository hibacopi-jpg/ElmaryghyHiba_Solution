using ElmaryghyHiba_MVC.Entities;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>Données de l'adhérent connecté, en lecture seule (RG15).</summary>
    public class EspaceClientViewModel
    {
        public Adherent Adherent { get; set; } = new();

        /// <summary>Abonnement en cours, sinon le prochain, sinon le dernier expiré.</summary>
        public Abonnement? Abonnement { get; set; }

        /// <summary>Dernier jour payé (EC07). Null si un paiement est à faire maintenant.</summary>
        public DateTime? ProchaineEcheance { get; set; }
    }
}
