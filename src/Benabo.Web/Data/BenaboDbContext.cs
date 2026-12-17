using Benabo.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Benabo.Web.Data;

public class BenaboDbContext(DbContextOptions<BenaboDbContext> options) : DbContext(options)
{
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Formation> Formations => Set<Formation>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<DemandeInscription> Demandes => Set<DemandeInscription>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Utilisateur>().HasIndex(u => u.Email).IsUnique();
        b.Entity<Utilisateur>().Property(u => u.Role).HasConversion<string>();

        // RG1 : code de formation unique
        b.Entity<Formation>().HasIndex(f => f.Code).IsUnique();

        b.Entity<Session>().Property(s => s.Etat).HasConversion<string>();
        b.Entity<Session>()
            .HasOne(s => s.Formation).WithMany(f => f.Sessions)
            .HasForeignKey(s => s.FormationId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Session>()
            .HasOne(s => s.Formateur).WithMany(u => u.SessionsAnimees)
            .HasForeignKey(s => s.FormateurId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<Session>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_Session_Dates", "DateFin >= DateDebut");
            t.HasCheckConstraint("CK_Session_Capacite", "CapaciteMax > 0");
        });

        b.Entity<DemandeInscription>().Property(d => d.Etat).HasConversion<string>();
        b.Entity<DemandeInscription>()
            .HasOne(d => d.Candidat).WithMany(u => u.Demandes)
            .HasForeignKey(d => d.CandidatId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<DemandeInscription>()
            .HasOne(d => d.Session).WithMany(s => s.Inscriptions)
            .HasForeignKey(d => d.SessionId).OnDelete(DeleteBehavior.SetNull);

        // SQLite ne sait pas trier sur decimal : on stocke le tarif en double.
        if (Database.IsSqlite())
            b.Entity<Formation>().Property(f => f.Tarif).HasConversion<double>();
    }
}
