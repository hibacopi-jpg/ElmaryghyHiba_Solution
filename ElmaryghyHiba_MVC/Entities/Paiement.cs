using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Entities
{
    public class Paiement
    {
        public int Id { get; set; }

        public int AdherentId { get; set; }
        public Adherent? Adherent { get; set; }

        /// <summary>Vide pour un paiement d'inscription.</summary>
        public int? AbonnementId { get; set; }
        public Abonnement? Abonnement { get; set; }

        public TypePaiement Type { get; set; } = TypePaiement.Abonnement;
        public decimal Montant { get; set; }
        public DateTime DatePaiement { get; set; }
        public DateTime? PeriodeDebut { get; set; }
        public DateTime? PeriodeFin { get; set; }
        public ModePaiement ModePaiement { get; set; }
        public StatutPaiement Statut { get; set; } = StatutPaiement.Valide;

        /// <summary>RG07 : un paiement annulé garde sa ligne, avec la date et la raison.</summary>
        public DateTime? DateAnnulation { get; set; }
        public string? MotifAnnulation { get; set; }

        /// <summary>Vrai si le paiement est validé et que sa période contient ce jour.</summary>
        public bool Couvre(DateTime jour) =>
            Statut == StatutPaiement.Valide
            && PeriodeDebut <= jour.Date
            && PeriodeFin >= jour.Date;
    }
}