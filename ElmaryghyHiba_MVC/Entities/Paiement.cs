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
    }
}