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
        public Formule Formule { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }

        /// <summary>Prix au moment de la création : il ne change plus si les tarifs changent.</summary>
        public decimal Prix { get; set; }
        public StatutAbonnement Statut { get; set; } = StatutAbonnement.EnAttentePaiement;
        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();

        // Les membres ci-dessous ne créent pas de colonne : ils appliquent les règles de gestion.
        // ResteAPayer a besoin que la liste Paiements soit chargée (Include).

        /// <summary>Prix moins les paiements validés. Un paiement annulé ne compte pas (RG07).</summary>
        public decimal ResteAPayer() =>
            Prix - Paiements.Where(p => p.Statut == StatutPaiement.Valide).Sum(p => p.Montant);

        /// <summary>RG04 : expiré dès que la date de fin est passée, sinon le statut enregistré.</summary>
        public StatutAbonnement StatutAu(DateTime jour) =>
            DateFin.Date < jour.Date ? StatutAbonnement.Expire : Statut;

        public bool ContientLe(DateTime jour) => DateDebut.Date <= jour.Date && DateFin.Date >= jour.Date;

        /// <summary>RG06 : actif quand tout est payé, sinon en attente de paiement.</summary>
        public StatutAbonnement StatutSelonPaiements() =>
            ResteAPayer() > 0 ? StatutAbonnement.EnAttentePaiement : StatutAbonnement.Actif;

        /// <summary>À appeler après chaque paiement ou annulation. Une suspension n'est pas levée par un paiement.</summary>
        public void RecalculerStatut()
        {
            if (Statut != StatutAbonnement.Suspendu)
            {
                Statut = StatutSelonPaiements();
            }
        }
    }
}
