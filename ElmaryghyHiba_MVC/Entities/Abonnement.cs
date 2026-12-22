using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Entities
{
    public class Abonnement
    {
        public int Id { get; set; }

        public int AdherentId { get; set; }
        public Adherent? Adherent { get; set; }

        public int TypeAbonnementId { get; set; }
        public TypeAbonnement? TypeAbonnement { get; set; }

        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal Prix { get; set; }
        public StatutAbonnement Statut { get; set; } = StatutAbonnement.EnAttentePaiement;
        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
    }
}