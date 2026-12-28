using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Services
{
    /// <summary>Traduit les énumérations en textes français et en classes CSS.</summary>
    public static class Libelles
    {
        public static string Texte(this Situation s) => s switch
        {
            Situation.Actif => "Actif",
            Situation.Attente => "En attente de paiement",
            Situation.Expire => "Expiré",
            Situation.Suspendu => "Suspendu",
            Situation.Desactive => "Désactivé",
            _ => "Aucun abonnement"
        };

        /// <summary>Fin de la classe CSS : badge-actif, badge-expire...</summary>
        public static string Classe(this Situation s) => s.ToString().ToLowerInvariant();

        public static Situation VersSituation(this StatutAbonnement statut) => statut switch
        {
            StatutAbonnement.Actif => Situation.Actif,
            StatutAbonnement.EnAttentePaiement => Situation.Attente,
            StatutAbonnement.Suspendu => Situation.Suspendu,
            _ => Situation.Expire
        };

        public static string Texte(this StatutAbonnement statut) => statut.VersSituation().Texte();

        public static string Texte(this Formule formule) => formule switch
        {
            Formule.Complet => "Musculation / cardio + taekwondo",
            Formule.Taekwondo => "Taekwondo seul",
            _ => "Musculation / cardio"
        };

        /// <summary>« Femmes » ou « Hommes » : les journées où la personne peut venir.</summary>
        public static string Journees(this Genre? genre) => genre switch
        {
            Genre.Femme => "Femmes",
            Genre.Homme => "Hommes",
            _ => "À préciser"
        };

        public static string Texte(this ModePaiement mode) => mode == ModePaiement.CarteBancaire ? "Carte" : "Espèces";
    }
}
