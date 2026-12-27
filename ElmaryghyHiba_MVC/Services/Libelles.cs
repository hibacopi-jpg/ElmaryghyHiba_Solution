using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Services
{
    /// <summary>Traduit les énumérations en textes français et en couleurs Bootstrap.</summary>
    public static class Libelles
    {
        public static string Texte(this StatutAbonnement statut) => statut switch
        {
            StatutAbonnement.EnAttentePaiement => "En attente de paiement",
            StatutAbonnement.Actif => "Actif",
            StatutAbonnement.Suspendu => "Suspendu",
            _ => "Expiré"
        };

        public static string Couleur(this StatutAbonnement statut) => statut switch
        {
            StatutAbonnement.EnAttentePaiement => "bg-warning text-dark",
            StatutAbonnement.Actif => "bg-success",
            StatutAbonnement.Suspendu => "bg-secondary",
            _ => "bg-danger"
        };

        public static string Texte(this ModePaiement mode) =>
            mode == ModePaiement.Especes ? "Espèces" : "Carte bancaire";

        public static string Texte(this StatutPaiement statut) =>
            statut == StatutPaiement.Valide ? "Validé" : "Annulé";

        public static string Texte(this ResultatControle resultat) =>
            resultat == ResultatControle.Autorise ? "Autorisé" : "Refusé";
    }
}
