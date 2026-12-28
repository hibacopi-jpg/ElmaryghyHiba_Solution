namespace ElmaryghyHiba_MVC.Models
{
    public enum StatutAbonnement
    {
        EnAttentePaiement,
        Actif,
        Suspendu,
        Expire
    }

    public enum ModePaiement
    {
        Especes,
        CarteBancaire
    }

    public enum StatutPaiement
    {
        Valide,
        Annule
    }

    /// <summary>À qui la salle est réservée ce jour-là.</summary>
    public enum PublicJour
    {
        Femmes,
        Hommes,
        Ferme
    }

    public enum ResultatControle
    {
        Autorise,
        Refuse
    }
}