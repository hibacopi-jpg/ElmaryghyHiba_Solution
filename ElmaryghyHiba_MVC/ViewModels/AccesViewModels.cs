using ElmaryghyHiba_MVC.Entities;

namespace ElmaryghyHiba_MVC.ViewModels
{
    /// <summary>
    /// Réponse d'un contrôle, envoyée en JSON à js/app.js qui l'affiche en grand (vert ou rouge).
    /// </summary>
    public class ResultatControleViewModel
    {
        public bool Autorise { get; set; }
        public string? Motif { get; set; }

        // Vides si le code est inconnu
        public string? Nom { get; set; }
        public string? Initiales { get; set; }

        /// <summary>« Mensuel, jusqu'au 31/12/2026 ».</summary>
        public string? Abonnement { get; set; }

        /// <summary>« 28/12/2026 à 18 h 05 ».</summary>
        public string Moment { get; set; } = string.Empty;
        public bool Simulation { get; set; }
    }

    /// <summary>Historique des accès avec ses filtres.</summary>
    public class AccesIndexViewModel
    {
        public string? Q { get; set; }
        public DateTime? Du { get; set; }
        public DateTime? Au { get; set; }

        /// <summary>oui = autorisés, non = refusés, vide = tous.</summary>
        public string? Resultat { get; set; }
        public int Refuses { get; set; }
        public List<Acces> Lignes { get; set; } = new();
        public SuiteViewModel Suite { get; set; } = new();
    }

    /// <summary>Page du scanner, avec ses outils de démonstration.</summary>
    public class ScannerViewModel
    {
        /// <summary>Les 7 prochains jours : date et « mardi 29/12, journée hommes ».</summary>
        public List<(DateTime Date, string Texte)> Jours { get; set; } = new();

        /// <summary>Un adhérent par situation : « Actif, homme », « Expiré »...</summary>
        public List<(string Cas, int Id, string Nom)> Essais { get; set; } = new();
    }

    /// <summary>Ce que le scanner envoie au serveur.</summary>
    public class ControleViewModel
    {
        public string? Code { get; set; }

        /// <summary>Vrai si le code vient de la caméra, faux s'il a été écrit ou lu dans une image.</summary>
        public bool Camera { get; set; }
    }

    /// <summary>Essai lancé depuis les outils de démonstration.</summary>
    public class EssaiViewModel
    {
        /// <summary>Vide pour essayer un code inconnu.</summary>
        public int? AdherentId { get; set; }

        /// <summary>Vide pour contrôler maintenant.</summary>
        public DateTime? Jour { get; set; }
        public TimeSpan? Heure { get; set; }
    }
}
