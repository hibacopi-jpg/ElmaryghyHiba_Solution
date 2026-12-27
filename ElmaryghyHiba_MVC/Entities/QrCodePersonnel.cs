namespace ElmaryghyHiba_MVC.Entities
{
    public class QrCodePersonnel
    {
        public int Id { get; set; }

        public int AdherentId { get; set; }
        public Adherent? Adherent { get; set; }

        /// <summary>Empreinte SHA-256 du jeton : c'est elle qui est comparée au moment du scan.</summary>
        public string JetonHash { get; set; } = string.Empty;

        /// <summary>Jeton chiffré par le serveur, pour réafficher le QR à l'adhérent à chaque visite.</summary>
        public string JetonChiffre { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        public bool EstRevoque { get; set; }
    }
}