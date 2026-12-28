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
        public string TypeControle { get; set; } = TypesControle.Qr;

        /// <summary>Code lu, gardé seulement s'il est inconnu. Un vrai code n'est jamais écrit en clair.</summary>
        public string? CodeInconnu { get; set; }

        /// <summary>Vrai pour un essai fait avec les outils de démonstration du scanner.</summary>
        public bool EstSimulation { get; set; }
    }
}