namespace ElmaryghyHiba_MVC.Entities
{
    public class Activite
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<TypeAbonnementActivite> TypesAbonnement { get; set; } = new List<TypeAbonnementActivite>();
    }
}