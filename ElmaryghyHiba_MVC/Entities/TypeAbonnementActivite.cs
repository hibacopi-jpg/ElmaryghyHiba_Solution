namespace ElmaryghyHiba_MVC.Entities
{
    public class TypeAbonnementActivite
    {
        public int TypeAbonnementId { get; set; }
        public TypeAbonnement? TypeAbonnement { get; set; }

        public int ActiviteId { get; set; }
        public Activite? Activite { get; set; }
    }
}