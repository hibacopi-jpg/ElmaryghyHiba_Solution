namespace ElmaryghyHiba_MVC.Models
{
    /// <summary>Motifs de refus prévus par la règle RG09.</summary>
    public static class MotifsRefus
    {
        public const string QrInconnuOuRevoque = "QR inconnu ou révoqué";
        public const string AdherentDesactive = "Adhérent désactivé";
        public const string AucunAbonnement = "Aucun abonnement";
        public const string AbonnementExpire = "Abonnement expiré";
        public const string AbonnementSuspendu = "Abonnement suspendu";
        public const string PaiementRequis = "Paiement requis";
    }

    /// <summary>Façon dont le contrôle a été lancé.</summary>
    public static class TypesControle
    {
        public const string Qr = "QR";
        public const string Manuel = "Contrôle manuel";
    }
}
