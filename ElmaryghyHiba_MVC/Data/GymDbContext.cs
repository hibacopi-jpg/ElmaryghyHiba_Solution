using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElmaryghyHiba_MVC.Data
{
    public class GymDbContext : IdentityDbContext<Utilisateur>, IDataProtectionKeyContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        public DbSet<Adherent> Adherents { get; set; }
        public DbSet<TypeAbonnement> TypesAbonnement { get; set; }
        public DbSet<Abonnement> Abonnements { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<Acces> Acces { get; set; }
        public DbSet<TokenActivation> TokensActivation { get; set; }
        public DbSet<QrCodePersonnel> QrCodes { get; set; }
        public DbSet<Activite> Activites { get; set; }
        public DbSet<TypeAbonnementActivite> TypesAbonnementActivites { get; set; }
        public DbSet<ParametresSalle> ParametresSalle { get; set; }
        public DbSet<HoraireJour> Horaires { get; set; }

        /// <summary>Clés qui chiffrent les cookies et les QR Codes (gérées par ASP.NET Core).</summary>
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Clé composée de la table de jonction (relation N-N)
            modelBuilder.Entity<TypeAbonnementActivite>()
                .HasKey(x => new { x.TypeAbonnementId, x.ActiviteId });

            modelBuilder.Entity<TypeAbonnementActivite>()
                .HasOne(x => x.TypeAbonnement)
                .WithMany(t => t.Activites)
                .HasForeignKey(x => x.TypeAbonnementId);

            modelBuilder.Entity<TypeAbonnementActivite>()
                .HasOne(x => x.Activite)
                .WithMany(a => a.TypesAbonnement)
                .HasForeignKey(x => x.ActiviteId);

            // RG02 : téléphone unique
            modelBuilder.Entity<Adherent>()
                .HasIndex(a => a.Telephone)
                .IsUnique();

            // Relation 1 - 0..1 entre le compte de connexion et la fiche adhérent
            modelBuilder.Entity<Adherent>()
                .HasOne(a => a.Utilisateur)
                .WithOne(u => u.Adherent)
                .HasForeignKey<Adherent>(a => a.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);

            // Empreintes SHA-256 des jetons : 64 caractères, uniques, recherche rapide
            modelBuilder.Entity<QrCodePersonnel>().Property(q => q.JetonHash).HasMaxLength(64);
            modelBuilder.Entity<QrCodePersonnel>().HasIndex(q => q.JetonHash).IsUnique();
            modelBuilder.Entity<TokenActivation>().Property(t => t.JetonHash).HasMaxLength(64);
            modelBuilder.Entity<TokenActivation>().HasIndex(t => t.JetonHash).IsUnique();

            // Historique trié et filtré par date
            modelBuilder.Entity<Acces>().HasIndex(a => a.DateHeure);

            // Noms uniques dans le catalogue
            modelBuilder.Entity<TypeAbonnement>().Property(t => t.Libelle).HasMaxLength(50);
            modelBuilder.Entity<TypeAbonnement>().HasIndex(t => t.Libelle).IsUnique();
            modelBuilder.Entity<Activite>().Property(a => a.Nom).HasMaxLength(50);
            modelBuilder.Entity<Activite>().HasIndex(a => a.Nom).IsUnique();

            // Un type utilisé par un abonnement ne peut pas être supprimé
            modelBuilder.Entity<Abonnement>()
                .HasOne(a => a.TypeAbonnement)
                .WithMany(t => t.Abonnements)
                .HasForeignKey(a => a.TypeAbonnementId)
                .OnDelete(DeleteBehavior.Restrict);

            // Réglages de la salle : une ligne par jour de la semaine, de 0 (dimanche) à 6 (samedi)
            modelBuilder.Entity<HoraireJour>().HasKey(h => h.Jour);
            modelBuilder.Entity<HoraireJour>().Property(h => h.Jour).ValueGeneratedNever();
            modelBuilder.Entity<HoraireJour>().Property(h => h.Public).HasConversion<string>().HasMaxLength(10);
            modelBuilder.Entity<ParametresSalle>().Property(p => p.Telephone).HasMaxLength(20);
            modelBuilder.Entity<ParametresSalle>().Property(p => p.Adresse).HasMaxLength(200);
            modelBuilder.Entity<ParametresSalle>().Property(p => p.TarifTaekwondo).HasPrecision(10, 2);
            modelBuilder.Entity<ParametresSalle>().Property(p => p.TarifInscription).HasPrecision(10, 2);

            // Précision des montants
            modelBuilder.Entity<TypeAbonnement>().Property(t => t.PrixDefaut).HasPrecision(10, 2);
            modelBuilder.Entity<Abonnement>().Property(a => a.Prix).HasPrecision(10, 2);
            modelBuilder.Entity<Paiement>().Property(p => p.Montant).HasPrecision(10, 2);

            // Éviter les chemins de suppression en cascade multiples (SQL Server)
            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Adherent)
                .WithMany(a => a.Paiements)
                .HasForeignKey(p => p.AdherentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Abonnement)
                .WithMany(a => a.Paiements)
                .HasForeignKey(p => p.AbonnementId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enums stockés en texte (lisibles dans la base)
            modelBuilder.Entity<Adherent>().Property(a => a.Genre).HasConversion<string>().HasMaxLength(10);
            // Valeurs par défaut pour les lignes créées avant l'ajout de ces colonnes
            modelBuilder.Entity<Abonnement>().Property(a => a.Formule).HasConversion<string>().HasMaxLength(20)
                .HasDefaultValue(Formule.Musculation).HasSentinel(Formule.Musculation);
            modelBuilder.Entity<Paiement>().Property(p => p.Type).HasConversion<string>().HasMaxLength(20)
                .HasDefaultValue(TypePaiement.Abonnement).HasSentinel(TypePaiement.Abonnement);
            modelBuilder.Entity<Paiement>().Property(p => p.MotifAnnulation).HasMaxLength(200);
            modelBuilder.Entity<Acces>().Property(a => a.CodeInconnu).HasMaxLength(60);
            modelBuilder.Entity<Abonnement>().Property(a => a.Statut).HasConversion<string>();
            modelBuilder.Entity<Paiement>().Property(p => p.Statut).HasConversion<string>();
            modelBuilder.Entity<Paiement>().Property(p => p.ModePaiement).HasConversion<string>();
            modelBuilder.Entity<Acces>().Property(a => a.Resultat).HasConversion<string>();
        }
    }
}