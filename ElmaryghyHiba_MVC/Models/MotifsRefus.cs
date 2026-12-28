namespace ElmaryghyHiba_MVC.Models
{
    /// <summary>Raisons de refus à l'entrée (règle RG09), dans l'ordre où elles sont vérifiées.</summary>
    public static class MotifsRefus
    {
        public const string QrInconnu = "QR Code inconnu";
        public const string AdherentDesactive = "Adhérent désactivé";
        public const string AucunAbonnement = "Aucun abonnement en cours";
        public const string AbonnementExpire = "Abonnement expiré";
        public const string AbonnementSuspendu = "Abonnement suspendu";
        public const string PaiementRequis = "Paiement requis";
        public const string GenreManquant = "Fiche à compléter : femme ou homme";
        public const string JourneeFemmes = "Journée réservée aux femmes";
        public const string JourneeHommes = "Journée réservée aux hommes";
        public const string SalleFermee = "Salle fermée";
    }

    /// <summary>Façon dont le contrôle a été lancé.</summary>
    public static class TypesControle
    {
        public const string Qr = "QR Code";
        public const string Code = "Code saisi";
        public const string Manuel = "Contrôle manuel";
    }
}
