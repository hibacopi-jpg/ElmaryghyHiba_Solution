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
        public decimal Prix { get; set; }
        public StatutAbonnement Statut { get; set; } = StatutAbonnement.EnAttentePaiement;
        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();

        // Les méthodes ci-dessous ne créent pas de colonne : elles appliquent les règles de gestion.
        // Elles ont besoin que la liste Paiements soit chargée (Include).

        /// <summary>RG04 : expiré dès que la date de fin est passée, sinon le statut enregistré.</summary>
        public StatutAbonnement StatutAu(DateTime jour) =>
            DateFin.Date < jour.Date ? StatutAbonnement.Expire : Statut;

        /// <summary>Le jour est-il payé (couvert par un paiement validé) ?</summary>
        public bool EstPayeAu(DateTime jour) => Paiements.Any(p => p.Couvre(jour));

        /// <summary>Dernier jour payé sans interruption à partir de ce jour, ou null si ce jour n'est pas payé.</summary>
        public DateTime? PayeJusquAu(DateTime jour)
        {
            if (!EstPayeAu(jour))
            {
                return null;
            }
            while (jour < DateFin && EstPayeAu(jour.AddDays(1)))
            {
                jour = jour.AddDays(1);
            }
            return jour;
        }

        /// <summary>RG08 : en cours, non suspendu et jour non payé.</summary>
        public bool EstImpayeAu(DateTime jour) =>
            DateDebut.Date <= jour.Date
            && StatutAu(jour) is (StatutAbonnement.Actif or StatutAbonnement.EnAttentePaiement)
            && !EstPayeAu(jour);

        /// <summary>RG06 : Actif si un paiement validé couvre la date de début, sinon en attente.</summary>
        public void RecalculerStatut()
        {
            if (Statut != StatutAbonnement.Suspendu)
            {
                Statut = StatutSelonPaiements();
            }
        }

        public StatutAbonnement StatutSelonPaiements() =>
            EstPayeAu(DateDebut) ? StatutAbonnement.Actif : StatutAbonnement.EnAttentePaiement;
    }
}
