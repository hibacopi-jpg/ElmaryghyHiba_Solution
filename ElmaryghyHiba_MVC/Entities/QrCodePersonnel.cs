namespace ElmaryghyHiba_MVC.Entities
{
    public class QrCodePersonnel
    {
        public int Id { get; set; }

        public int AdherentId { get; set; }
        public Adherent? Adherent { get; set; }

        public string JetonHash { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        public bool EstRevoque { get; set; }
    }
}