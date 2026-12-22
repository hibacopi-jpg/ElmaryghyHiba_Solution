namespace ElmaryghyHiba_MVC.Entities
{
    public class TypeAbonnement
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = string.Empty;
        public int DureeMois { get; set; }
        public decimal PrixDefaut { get; set; }

        public ICollection<Abonnement> Abonnements { get; set; } = new List<Abonnement>();
        public ICollection<TypeAbonnementActivite> Activites { get; set; } = new List<TypeAbonnementActivite>();
    }
}