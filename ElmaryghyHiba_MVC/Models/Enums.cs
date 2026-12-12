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

    public enum ResultatControle
    {
        Autorise,
        Refuse
    }
}