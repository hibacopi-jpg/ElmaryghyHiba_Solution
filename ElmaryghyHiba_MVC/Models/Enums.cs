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

    /// <summary>Fixe les jours d'accès : journées femmes ou journées hommes.</summary>
    public enum Genre
    {
        Femme,
        Homme
    }

    /// <summary>Ce que l'adhérent peut faire avec son abonnement.</summary>
    public enum Formule
    {
        Musculation,
        Complet,
        Taekwondo
    }

    public enum TypePaiement
    {
        Abonnement,
        Inscription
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