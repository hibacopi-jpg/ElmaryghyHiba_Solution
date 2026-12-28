namespace ElmaryghyHiba_MVC.Entities
{
    /// <summary>
    /// Réglages de la salle : la table contient une seule ligne.
    /// Les prix mensuel, trimestriel... sont dans TypeAbonnement.PrixDefaut.
    /// </summary>
    public class ParametresSalle
    {
        public int Id { get; set; }
        public string Telephone { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;

        /// <summary>Prix du taekwondo pour un mois, en dirhams.</summary>
        public decimal TarifTaekwondo { get; set; }

        /// <summary>Inscription + assurance, à payer une seule fois.</summary>
        public decimal TarifInscription { get; set; }
    }
}
