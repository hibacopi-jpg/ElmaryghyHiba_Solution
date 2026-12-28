using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Entities
{
    /// <summary>Horaires d'un jour de la semaine : la table contient 7 lignes.</summary>
    public class HoraireJour
    {
        /// <summary>0 = dimanche, 1 = lundi... comme DayOfWeek en C#. C'est la clé de la table.</summary>
        public int Jour { get; set; }
        public PublicJour Public { get; set; }

        /// <summary>Heure d'ouverture, de 0 à 24.</summary>
        public int Ouvre { get; set; }

        /// <summary>Heure de fermeture, de 0 à 24. 24 veut dire minuit.</summary>
        public int Ferme { get; set; }

        /// <summary>La salle est-elle ouverte à ce moment (le moment doit tomber ce jour-là) ?</summary>
        public bool EstOuverteA(DateTime moment) =>
            Public != PublicJour.Ferme
            && moment.TimeOfDay >= TimeSpan.FromHours(Ouvre)
            && moment.TimeOfDay < TimeSpan.FromHours(Ferme);
    }
}
