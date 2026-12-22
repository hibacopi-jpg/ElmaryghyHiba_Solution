namespace ElmaryghyHiba_MVC.Entities
{
    public class TokenActivation
    {
        public int Id { get; set; }

        public int AdherentId { get; set; }
        public Adherent? Adherent { get; set; }

        public string JetonHash { get; set; } = string.Empty;
        public DateTime DateExpiration { get; set; }
        public bool EstUtilise { get; set; }
    }
}