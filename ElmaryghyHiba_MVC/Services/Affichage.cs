using System.Globalization;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;

namespace ElmaryghyHiba_MVC.Services
{
    /// <summary>Façon d'écrire les prix, les dates et les téléphones, la même sur toutes les pages.</summary>
    public static class Affichage
    {
        private static readonly CultureInfo Francais = CultureInfo.GetCultureInfo("fr-FR");

        /// <summary>Noms des jours, de 0 (dimanche) à 6 (samedi).</summary>
        public static readonly string[] Jours =
            ["dimanche", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi"];

        /// <summary>200 → « 200 », 1200 → « 1 200 » (avec une espace qui ne coupe pas la ligne).</summary>
        public static string Nombre(decimal n) =>
            n.ToString("#,0.##", Francais).Replace('\u202F', '\u00A0').Replace(' ', '\u00A0');

        public static string Dh(decimal montant) => Nombre(montant) + "\u00A0DH";

        public static string Date(DateTime d) => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        public static string DateLongue(DateTime d) => d.ToString("dddd d MMMM yyyy", Francais);

        /// <summary>Valeur attendue par un champ de type date : 2026-01-31.</summary>
        public static string DateChamp(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        /// <summary>Moment à l'heure du Maroc : « 31/01/2026 à 18 h 05 ».</summary>
        public static string Moment(DateTime m) => $"{Date(m)} à {m:HH} h {m:mm}";

        /// <summary>0612345678 → « 06 12 34 56 78 ».</summary>
        public static string Telephone(string t) =>
            string.Join(' ', t.Chunk(2).Select(paire => new string(paire)));

        /// <summary>0612345678 → « 212612345678 », la forme demandée par WhatsApp.</summary>
        public static string TelephoneInternational(string t) => t.StartsWith('0') ? "212" + t[1..] : t;

        /// <summary>« +212 6 12 34 56 78 » ou « 06.12.34.56.78 » → « 0612345678 ».</summary>
        public static string NormaliserTelephone(string? t)
        {
            var n = new string((t ?? "").Where(c => !" .-()\u00A0\t".Contains(c)).ToArray());
            if (n.StartsWith("+212")) return "0" + n[4..];
            if (n.StartsWith("00212")) return "0" + n[5..];
            return n.Length == 12 && n.StartsWith("212") ? "0" + n[3..] : n;
        }

        public static string Heure(int h) => h == 24 ? "minuit" : h + "\u00A0h";

        public static string Plage(HoraireJour h) =>
            h.Public == PublicJour.Ferme ? "Fermé" : $"{Heure(h.Ouvre)} à {Heure(h.Ferme)}";

        /// <summary>Youssef El Amrani → « YA » (on saute « El » et « Al »).</summary>
        public static string Initiales(string prenom, string nom)
        {
            var court = nom.StartsWith("El ") || nom.StartsWith("Al ") ? nom[3..] : nom;
            return (prenom[..1] + court[..1]).ToUpper(Francais);
        }

        /// <summary>« Mensuel, 01/12/2026 au 31/12/2026 » ou « Inscription + assurance ».</summary>
        public static string PayePour(Abonnement? a) =>
            a == null ? "Inscription + assurance" : $"{a.TypeAbonnement!.Libelle}, {Date(a.DateDebut)} au {Date(a.DateFin)}";

        /// <summary>« Femmes », « Hommes » ou « Fermé ».</summary>
        public static string Texte(this PublicJour p) => p == PublicJour.Ferme ? "Fermé" : p.ToString();

        /// <summary>Classe CSS et mot en minuscules : femmes, hommes, ferme.</summary>
        public static string Classe(this PublicJour p) => p.ToString().ToLowerInvariant();
    }
}
