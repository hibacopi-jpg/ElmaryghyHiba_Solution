using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Entities
{
    public class Acces
    {
        public int Id { get; set; }

        public int? AdherentId { get; set; }
        public Adherent? Adherent { get; set; }

        public DateTime DateHeure { get; set; } = DateTime.UtcNow;
        public ResultatControle Resultat { get; set; }
        public string? Motif { get; set; }
        public string TypeControle { get; set; } = "QR";
    }
}