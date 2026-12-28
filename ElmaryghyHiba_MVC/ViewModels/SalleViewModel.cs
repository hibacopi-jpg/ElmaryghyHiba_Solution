using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Services;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>Informations de la salle affichées sur le site public.</summary>
    public class SalleViewModel
    {
        public string Telephone { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public decimal Taekwondo { get; set; }
        public decimal Inscription { get; set; }

        /// <summary>Mensuel, trimestriel... du plus court au plus long.</summary>
        public List<TypeAbonnement> Types { get; set; } = new();

        /// <summary>Clé : 0 = dimanche, 1 = lundi...</summary>
        public Dictionary<int, HoraireJour> Horaires { get; set; } = new();

        /// <summary>Ouvert ou fermé en ce moment (pages Accueil et Horaires).</summary>
        public StatutSalle? Statut { get; set; }

        /// <summary>Prix d'un mois de musculation et cardio.</summary>
        public decimal Mensuel => Types.FirstOrDefault(t => t.DureeMois == 1)?.PrixDefaut ?? 0;
        public decimal Complet => Mensuel + Taekwondo;
        public decimal PremierMois => Mensuel + Inscription;

        public string TelephoneAffiche => Affichage.Telephone(Telephone);
        public string TelephoneInternational => Affichage.TelephoneInternational(Telephone);

        /// <summary>Lien qui ouvre WhatsApp, avec un message déjà écrit si besoin.</summary>
        public string WhatsApp(string? texte = null) =>
            $"https://wa.me/{TelephoneInternational}" + (texte == null ? "" : "?text=" + Uri.EscapeDataString(texte));

        /// <summary>La semaine dans l'ordre d'affichage : lundi à dimanche.</summary>
        public IEnumerable<HoraireJour> Semaine => new[] { 1, 2, 3, 4, 5, 6, 0 }.Select(j => Horaires[j]);
    }

    /// <summary>Salle ouverte ou fermée en ce moment.</summary>
    public record StatutSalle(bool Ouvert, string Texte, int Jour);
}
