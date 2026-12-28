using ElmaryghyHiba_MVC.Entities;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>Indicateurs du tableau de bord (section 10 du cahier des charges).</summary>
    public class DashboardViewModel
    {
        public DateTime Jour { get; set; }
        public decimal RevenusDuMois { get; set; }
        public int EntreesDuJour { get; set; }
        public int TotalAdherents { get; set; }
        public int Actifs { get; set; }
        public int Expires { get; set; }
        public int ExpirentBientot { get; set; }
        public int JoursProcheExpiration { get; set; }
        public int NombreImpayes { get; set; }
        public decimal TotalImpayes { get; set; }
        public List<Acces> DerniersControles { get; set; } = new();

        // Graphiques (EG18)
        public List<PointGraphique> RevenusParMois { get; set; } = new();
        public List<PointGraphique> AdherentsParStatut { get; set; } = new();
        public List<PointGraphique> EntreesParJour { get; set; } = new();
    }

    /// <summary>Une barre d'un graphique : son nom, sa valeur et sa couleur.</summary>
    public record PointGraphique(string Nom, decimal Valeur, string Couleur);
}
