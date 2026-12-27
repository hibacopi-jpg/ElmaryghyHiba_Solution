using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using ElmaryghyHiba_MVC.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Data
{
    /// <summary>
    /// Adhérents fictifs pour la démonstration : un par situation à montrer.
    /// Ajoutés seulement avec le profil « demo » (option --demo), et une seule fois.
    /// </summary>
    public static class DonneesDemo
    {
        private const string MotDePasseDemo = "Demo2026";

        public static async Task AjouterAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<GymDbContext>();
            if (await context.Adherents.AnyAsync(a => a.Telephone.StartsWith("06000000")))
            {
                return;
            }

            var types = await context.TypesAbonnement.OrderBy(t => t.DureeMois).ToListAsync();
            if (types.Count == 0)
            {
                return;
            }
            var court = types[0];
            var trimestriel = types.FirstOrDefault(t => t.DureeMois == 3) ?? court;
            var jour = HeureMaroc.Aujourdhui;

            // Accès autorisé : abonnement actif et payé, avec deux anciens abonnements
            var yassine = Creer("Amrani", "Yassine", "0600000001", jour.AddMonths(-5));
            Abonner(yassine, court, jour.AddMonths(-5), paye: true);
            Abonner(yassine, court, jour.AddMonths(-3), paye: true);
            Abonner(yassine, trimestriel, jour.AddDays(-10), paye: true);

            // Accès refusé : abonnement expiré
            var salma = Creer("Bennani", "Salma", "0600000002", jour.AddMonths(-4));
            Abonner(salma, court, jour.AddMonths(-2), paye: true);

            // Accès refusé : paiement requis
            var omar = Creer("Idrissi", "Omar", "0600000003", jour.AddDays(-3));
            Abonner(omar, court, jour.AddDays(-3), paye: false);

            // Abonnement qui expire bientôt
            var nadia = Creer("Tazi", "Nadia", "0600000004", jour.AddMonths(-2));
            Abonner(nadia, court, jour.AddMonths(-1).AddDays(4), paye: true);

            // Accès refusé : abonnement suspendu
            var karim = Creer("Fassi", "Karim", "0600000005", jour.AddMonths(-1));
            Abonner(karim, trimestriel, jour.AddDays(-20), paye: true).Statut = StatutAbonnement.Suspendu;

            // Accès refusé : adhérent désactivé
            var imane = Creer("Chraibi", "Imane", "0600000006", jour.AddMonths(-3));
            Abonner(imane, trimestriel, jour.AddDays(-15), paye: true);
            imane.EstActif = false;

            context.Adherents.AddRange(yassine, salma, omar, nadia, karim, imane);
            await context.SaveChangesAsync();

            // Trois comptes clients déjà activés, avec leur QR personnel
            foreach (var adherent in new[] { yassine, salma, omar })
            {
                await ActiverAsync(services, context, adherent);
            }

            var acces = services.GetRequiredService<IAccesService>();
            foreach (var adherent in new[] { nadia, karim, omar, yassine })
            {
                await acces.ControlerManuellementAsync(adherent.Id);
            }
        }

        private static Adherent Creer(string nom, string prenom, string telephone, DateTime inscription) => new()
        {
            Nom = nom,
            Prenom = prenom,
            Telephone = telephone,
            DateInscription = HeureMaroc.VersUtc(inscription)
        };

        private static Abonnement Abonner(Adherent adherent, TypeAbonnement type, DateTime debut, bool paye)
        {
            var abonnement = new Abonnement
            {
                TypeAbonnement = type,
                DateDebut = debut,
                DateFin = debut.AddMonths(type.DureeMois).AddDays(-1),
                Prix = type.PrixDefaut
            };
            if (paye)
            {
                abonnement.Paiements.Add(new Paiement
                {
                    Adherent = adherent,
                    Montant = type.PrixDefaut,
                    DatePaiement = HeureMaroc.VersUtc(debut),
                    PeriodeDebut = abonnement.DateDebut,
                    PeriodeFin = abonnement.DateFin,
                    ModePaiement = ModePaiement.Especes
                });
            }
            abonnement.RecalculerStatut();
            adherent.Abonnements.Add(abonnement);
            return abonnement;
        }

        private static async Task ActiverAsync(IServiceProvider services, GymDbContext context, Adherent adherent)
        {
            var utilisateurs = services.GetRequiredService<UserManager<Utilisateur>>();
            var compte = new Utilisateur { UserName = adherent.Telephone, PhoneNumber = adherent.Telephone };
            var resultat = await utilisateurs.CreateAsync(compte, MotDePasseDemo);
            if (!resultat.Succeeded)
            {
                return;
            }
            await utilisateurs.AddToRoleAsync(compte, Roles.Adherent);
            adherent.UtilisateurId = compte.Id;
            await context.SaveChangesAsync();
            await services.GetRequiredService<IQrCodeService>().CreerQrPersonnelAsync(adherent.Id);
        }
    }
}
