using ElmaryghyHiba_MVC.Entities;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>Indicateurs du tableau de bord (section 10 du cahier des charges).</summary>
    public class DashboardViewModel
    {
        public int TotalAdherents { get; set; }
        public int AdherentsActifs { get; set; }
        public int AbonnementsExpires { get; set; }
        public int AbonnementsProches { get; set; }
        public int JoursProcheExpiration { get; set; }
        public int PaiementsEnAttente { get; set; }
        public decimal RevenusDuMois { get; set; }
        public List<Acces> DernieresEntrees { get; set; } = new();

        // Graphiques (EG18)
        public List<PointGraphique> RevenusParMois { get; set; } = new();
        public List<PointGraphique> AdherentsParMois { get; set; } = new();
        public List<PointGraphique> AbonnementsParStatut { get; set; } = new();
    }

    public record PointGraphique(string Libelle, decimal Valeur);
}
