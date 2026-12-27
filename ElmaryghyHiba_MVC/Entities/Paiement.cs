using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Entities
{
    public class Paiement
    {
        public int Id { get; set; }

        public int AdherentId { get; set; }
        public Adherent? Adherent { get; set; }

        public int AbonnementId { get; set; }
        public Abonnement? Abonnement { get; set; }

        public decimal Montant { get; set; }
        public DateTime DatePaiement { get; set; }
        public DateTime PeriodeDebut { get; set; }
        public DateTime PeriodeFin { get; set; }
        public ModePaiement ModePaiement { get; set; }
        public StatutPaiement Statut { get; set; } = StatutPaiement.Valide;

        /// <summary>Vrai si le paiement est validé et que sa période contient ce jour.</summary>
        public bool Couvre(DateTime jour) =>
            Statut == StatutPaiement.Valide
            && PeriodeDebut.Date <= jour.Date
            && PeriodeFin.Date >= jour.Date;
    }
}