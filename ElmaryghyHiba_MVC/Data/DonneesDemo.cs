using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Data
{
    /// <summary>
    /// Données de démonstration : 30 adhérents inventés, leurs abonnements, leurs paiements et 2 mois d'entrées.
    /// Elles sont ajoutées une seule fois, et seulement si la salle n'a encore aucun abonnement,
    /// aucun paiement et aucun accès. Rien n'est jamais modifié ni supprimé.
    /// </summary>
    public static class DonneesDemo
    {
        public const string TelephoneDemo = "0612345678";
        public const string MotDePasseDemo = "Membre@2026";

        private enum Cas { Actif, Bientot, Expire, Attente, Suspendu, Desactive }

        // Ancienneté : en mois
        private record Personne(string Prenom, string Nom, Genre Genre, string Telephone,
            Cas Cas, int DureeMois, Formule Formule, int Anciennete);

        private static readonly Personne[] Personnes =
        [
            new("Youssef", "Benali", Genre.Homme, "0612345678", Cas.Actif, 1, Formule.Musculation, 6),
            new("Khadija", "El Amrani", Genre.Femme, "0661204518", Cas.Actif, 1, Formule.Musculation, 6),
            new("Mehdi", "Tazi", Genre.Homme, "0670318842", Cas.Actif, 3, Formule.Complet, 6),
            new("Salma", "Bennani", Genre.Femme, "0613977205", Cas.Actif, 1, Formule.Complet, 5),
            new("Hamza", "Ouazzani", Genre.Homme, "0654410967", Cas.Actif, 1, Formule.Taekwondo, 5),
            new("Imane", "Chraibi", Genre.Femme, "0677562310", Cas.Actif, 3, Formule.Musculation, 5),
            new("Anas", "Berrada", Genre.Homme, "0622845093", Cas.Actif, 1, Formule.Musculation, 4),
            new("Fatima Zahra", "Idrissi", Genre.Femme, "0668719434", Cas.Actif, 1, Formule.Taekwondo, 4),
            new("Omar", "Lahlou", Genre.Homme, "0707153286", Cas.Actif, 6, Formule.Musculation, 3),
            new("Nadia", "Fassi", Genre.Femme, "0615480729", Cas.Actif, 1, Formule.Musculation, 4),
            new("Rachid", "Ziani", Genre.Homme, "0673096651", Cas.Actif, 1, Formule.Musculation, 3),
            new("Meryem", "Alaoui", Genre.Femme, "0650237718", Cas.Actif, 12, Formule.Musculation, 3),
            new("Ayoub", "Naciri", Genre.Homme, "0619664270", Cas.Actif, 1, Formule.Complet, 2),
            new("Houda", "Sebti", Genre.Femme, "0678341905", Cas.Actif, 1, Formule.Musculation, 2),
            new("Karim", "Benjelloun", Genre.Homme, "0664502837", Cas.Actif, 1, Formule.Musculation, 1),
            new("Soukaina", "Rami", Genre.Femme, "0611738846", Cas.Bientot, 1, Formule.Musculation, 5),
            new("Bilal", "Haddad", Genre.Homme, "0675920413", Cas.Bientot, 1, Formule.Musculation, 4),
            new("Zineb", "Kettani", Genre.Femme, "0703486192", Cas.Bientot, 3, Formule.Complet, 6),
            new("Abdelilah", "Mansouri", Genre.Homme, "0660851327", Cas.Expire, 1, Formule.Musculation, 5),
            new("Sanaa", "El Khattabi", Genre.Femme, "0616093574", Cas.Expire, 1, Formule.Musculation, 4),
            new("Reda", "Skalli", Genre.Homme, "0679447820", Cas.Expire, 3, Formule.Musculation, 6),
            new("Hajar", "Bouzidi", Genre.Femme, "0653718264", Cas.Expire, 1, Formule.Taekwondo, 3),
            new("Ismail", "Cherkaoui", Genre.Homme, "0621350998", Cas.Expire, 1, Formule.Musculation, 4),
            new("Amine", "El Fassi", Genre.Homme, "0667284155", Cas.Attente, 1, Formule.Musculation, 3),
            new("Ghita", "Lamrani", Genre.Femme, "0614609732", Cas.Attente, 1, Formule.Musculation, 2),
            new("Othmane", "Saidi", Genre.Homme, "0672815046", Cas.Attente, 3, Formule.Complet, 4),
            new("Asmae", "Belkadi", Genre.Femme, "0706932581", Cas.Attente, 1, Formule.Complet, 3),
            new("Tarik", "Moussaoui", Genre.Homme, "0655173609", Cas.Suspendu, 3, Formule.Musculation, 5),
            new("Loubna", "Hajji", Genre.Femme, "0618427390", Cas.Suspendu, 1, Formule.Musculation, 3),
            new("Driss", "Filali", Genre.Homme, "0674065812", Cas.Desactive, 1, Formule.Musculation, 5),
        ];

        public static async Task AjouterAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<GymDbContext>();
            if (await context.Abonnements.AnyAsync() || await context.Paiements.AnyAsync() || await context.Acces.AnyAsync()
                || await context.Adherents.AnyAsync(a => a.Telephone == TelephoneDemo))
            {
                return;
            }

            var types = await context.TypesAbonnement.ToListAsync();
            if (Personnes.Any(p => types.All(t => t.DureeMois != p.DureeMois)))
            {
                return; // le catalogue a été changé : les données de démonstration ne lui correspondent plus
            }

            // Tout ou rien : si une étape échoue, aucune donnée de démonstration n'est gardée
            await using var transaction = await context.Database.BeginTransactionAsync();
            var adherents = await AjouterAdherentsAsync(services, context, types);
            await AjouterComptesAsync(services, context, adherents);
            await transaction.CommitAsync();
        }

        private static async Task<List<Adherent>> AjouterAdherentsAsync(
            IServiceProvider services, GymDbContext context, List<TypeAbonnement> types)
        {
            var salle = await services.GetRequiredService<IParametresService>().LireAsync();
            var maintenant = HeureMaroc.Maintenant;
            var auj = maintenant.Date;
            var hasard = new Hasard(7);

            bool EstJourPour(Genre genre, DateTime date) =>
                salle.Horaires[(int)date.DayOfWeek].Public == (genre == Genre.Femme ? PublicJour.Femmes : PublicJour.Hommes);

            // Dernier jour, au plus tard à cette date, où la personne peut venir (et donc payer)
            DateTime JourDeVenue(Genre genre, DateTime date)
            {
                for (var i = 0; i < 7 && !EstJourPour(genre, date); i++)
                {
                    date = date.AddDays(-1);
                }
                return date;
            }

            var telephones = await context.Adherents.Select(a => a.Telephone).ToListAsync();
            var adherents = new List<Adherent>();
            var paiements = new List<Paiement>();
            var acces = new List<Acces>();

            foreach (var p in Personnes)
            {
                var type = types.Where(t => t.DureeMois == p.DureeMois).MinBy(t => t.Id)!;
                var prix = AbonnementService.CalculerPrix(type, p.Formule, salle.Taekwondo);
                DateTime FinPeriode(DateTime debut) => debut.AddMonths(p.DureeMois).AddDays(-1);

                // Fin du dernier abonnement selon la situation voulue
                var fin = p.Cas switch
                {
                    Cas.Bientot => auj.AddDays(hasard.Entre(1, 6)),
                    Cas.Expire => auj.AddDays(-hasard.Entre(4, 24)),
                    Cas.Desactive => auj.AddDays(-38),
                    Cas.Attente => FinPeriode(auj.AddDays(-hasard.Entre(1, 5))),
                    _ => FinPeriode(p.DureeMois > 3
                        ? auj.AddMonths(1 - p.Anciennete)
                        : auj.AddDays(-hasard.Entre(3, 20)))
                };

                // On remonte dans le temps, un abonnement après l'autre
                var debuts = new List<DateTime> { fin.AddDays(1).AddMonths(-p.DureeMois) };
                while (debuts[0].AddMonths(-p.DureeMois) >= auj.AddMonths(-p.Anciennete))
                {
                    debuts.Insert(0, debuts[0].AddMonths(-p.DureeMois));
                }

                var inscritLe = JourDeVenue(p.Genre, debuts[0]);
                var adherent = new Adherent
                {
                    Prenom = p.Prenom,
                    Nom = p.Nom,
                    Genre = p.Genre,
                    Telephone = p.Telephone,
                    DateInscription = HeureMaroc.VersUtc(inscritLe),
                    EstActif = p.Cas != Cas.Desactive
                };
                paiements.Add(new Paiement
                {
                    Adherent = adherent,
                    Type = TypePaiement.Inscription,
                    Montant = salle.Inscription,
                    DatePaiement = HeureMaroc.VersUtc(inscritLe),
                    ModePaiement = ModePaiement.Especes
                });

                var mode = hasard.Suivant() < 0.7 ? ModePaiement.Especes : ModePaiement.CarteBancaire;
                for (var n = 0; n < debuts.Count; n++)
                {
                    var dernier = n == debuts.Count - 1;
                    var abonnement = new Abonnement
                    {
                        Adherent = adherent,
                        TypeAbonnement = type,
                        Formule = p.Formule,
                        DateDebut = debuts[n],
                        DateFin = dernier ? fin : debuts[n + 1].AddDays(-1),
                        Prix = prix,
                        Statut = StatutAbonnement.Actif
                    };
                    adherent.Abonnements.Add(abonnement);
                    if (dernier && p.Cas == Cas.Attente)
                    {
                        abonnement.Statut = StatutAbonnement.EnAttentePaiement;
                        continue;
                    }
                    if (dernier && p.Cas == Cas.Suspendu)
                    {
                        abonnement.Statut = StatutAbonnement.Suspendu;
                    }
                    paiements.Add(new Paiement
                    {
                        Adherent = adherent,
                        Abonnement = abonnement,
                        Montant = prix,
                        DatePaiement = HeureMaroc.VersUtc(JourDeVenue(p.Genre, debuts[n])),
                        PeriodeDebut = abonnement.DateDebut,
                        PeriodeFin = abonnement.DateFin,
                        ModePaiement = hasard.Suivant() < 0.85 ? mode : ModePaiement.CarteBancaire
                    });
                }

                // Deux mois d'entrées : chaque personne a son heure habituelle et son assiduité
                var assiduite = 0.45 + hasard.Suivant() * 0.4;
                var heureHabituelle = hasard.Suivant() < 0.35 ? hasard.Entre(7, 11) : hasard.Entre(16, 21);
                for (var j = 60; j >= 0; j--)
                {
                    var date = auj.AddDays(-j);
                    if (date < inscritLe || salle.Horaires[(int)date.DayOfWeek].Public == PublicJour.Ferme)
                    {
                        continue;
                    }
                    var bonJour = EstJourPour(p.Genre, date);
                    if (hasard.Suivant() > (bonJour ? assiduite : 0.012))
                    {
                        continue;
                    }
                    var heure = Math.Max(7, heureHabituelle + hasard.Entre(-1, 1));
                    var moment = date.AddHours(heure).AddMinutes(hasard.Entre(0, 59));
                    if (moment > maintenant)
                    {
                        continue;
                    }

                    var ab = adherent.Abonnements.FirstOrDefault(a => a.DateDebut <= date && a.DateFin >= date);
                    string? motif = null;
                    if (ab == null) motif = MotifsRefus.AbonnementExpire;
                    else if (ab.Statut == StatutAbonnement.Suspendu && j < 12) motif = MotifsRefus.AbonnementSuspendu;
                    else if (ab.Statut == StatutAbonnement.EnAttentePaiement) motif = MotifsRefus.PaiementRequis;
                    else if (!bonJour) motif = p.Genre == Genre.Femme ? MotifsRefus.JourneeHommes : MotifsRefus.JourneeFemmes;

                    // Une personne refusée ne revient pas sans arrêt
                    if ((motif != null && bonJour && hasard.Suivant() > 0.4) || (p.Cas == Cas.Desactive && ab == null))
                    {
                        continue;
                    }
                    acces.Add(CreerAcces(moment, adherent, motif));
                }

                // Un numéro déjà pris par un vrai adhérent n'est pas réutilisé
                if (telephones.Contains(p.Telephone))
                {
                    paiements.RemoveAll(x => x.Adherent == adherent);
                    acces.RemoveAll(x => x.Adherent == adherent);
                    continue;
                }
                adherents.Add(adherent);
            }

            // Deux codes inconnus
            foreach (var (jours, heure, code) in new[] { (9, "18:42", "Z7-QQ4TK2MA"), (31, "19:05", "6111035002178") })
            {
                var date = auj.AddDays(-jours);
                if (salle.Horaires[(int)date.DayOfWeek].Public == PublicJour.Ferme)
                {
                    date = date.AddDays(-1);
                }
                var refus = CreerAcces(date + TimeSpan.Parse(heure), null, MotifsRefus.QrInconnu);
                refus.CodeInconnu = code;
                acces.Add(refus);
            }

            // Un paiement saisi deux fois par erreur, puis annulé
            var original = paiements.LastOrDefault(x => x.Adherent!.Telephone == "0622845093" && x.Type == TypePaiement.Abonnement);
            if (original != null)
            {
                paiements.Add(new Paiement
                {
                    Adherent = original.Adherent,
                    Abonnement = original.Abonnement,
                    Montant = original.Montant,
                    DatePaiement = original.DatePaiement,
                    PeriodeDebut = original.PeriodeDebut,
                    PeriodeFin = original.PeriodeFin,
                    ModePaiement = original.ModePaiement,
                    Statut = StatutPaiement.Annule,
                    DateAnnulation = original.DatePaiement,
                    MotifAnnulation = "Saisi deux fois"
                });
            }

            context.Adherents.AddRange(adherents);
            await context.SaveChangesAsync();
            context.Paiements.AddRange(paiements.OrderBy(x => x.DatePaiement));
            context.Acces.AddRange(acces.OrderBy(x => x.DateHeure));
            await context.SaveChangesAsync();
            return adherents;
        }

        private static Acces CreerAcces(DateTime moment, Adherent? adherent, string? motif) => new()
        {
            Adherent = adherent,
            DateHeure = HeureMaroc.VersUtc(moment),
            Resultat = motif == null ? ResultatControle.Autorise : ResultatControle.Refuse,
            Motif = motif,
            TypeControle = TypesControle.Qr
        };

        // Un compte de connexion et un QR Code personnel pour chaque adhérent
        private static async Task AjouterComptesAsync(IServiceProvider services, GymDbContext context, List<Adherent> adherents)
        {
            var utilisateurs = services.GetRequiredService<UserManager<Utilisateur>>();
            var qrCodes = services.GetRequiredService<IQrCodeService>();
            foreach (var adherent in adherents)
            {
                await qrCodes.CreerQrPersonnelAsync(adherent.Id);
                var compte = new Utilisateur
                {
                    UserName = adherent.Telephone,
                    PhoneNumber = adherent.Telephone,
                    PhoneNumberConfirmed = true
                };
                var resultat = await utilisateurs.CreateAsync(compte, MotDePasseDemo);
                if (!resultat.Succeeded)
                {
                    throw new InvalidOperationException("Compte de démonstration impossible à créer : "
                        + string.Join(" ", resultat.Errors.Select(e => e.Description)));
                }
                await utilisateurs.AddToRoleAsync(compte, Roles.Adherent);
                adherent.UtilisateurId = compte.Id;
            }
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Faux hasard : avec la même graine, on obtient toujours la même suite de nombres.
        /// La démonstration contient donc toujours les mêmes personnes et les mêmes habitudes.
        /// </summary>
        private sealed class Hasard(ulong graine)
        {
            public double Suivant()
            {
                graine = (graine * 1664525 + 1013904223) % 4294967296;
                return graine / 4294967296.0;
            }

            public int Entre(int a, int b) => a + (int)Math.Floor(Suivant() * (b - a + 1));
        }
    }
}
