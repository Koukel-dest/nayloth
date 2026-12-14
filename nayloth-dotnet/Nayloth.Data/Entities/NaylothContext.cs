using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Nayloth.Data.Entities;

public partial class NaylothContext : DbContext
{
    public NaylothContext(DbContextOptions<NaylothContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Affectation> Affectations { get; set; }

    public virtual DbSet<Agent> Agents { get; set; }

    public virtual DbSet<AgentCompetence> AgentCompetences { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Competence> Competences { get; set; }

    public virtual DbSet<Contrat> Contrats { get; set; }

    public virtual DbSet<Devi> Devis { get; set; }

    public virtual DbSet<Facture> Factures { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Affectation>(entity =>
        {
            entity.HasKey(e => e.IdAffectation).HasName("PRIMARY");

            entity.ToTable("affectation");

            entity.Property(e => e.IdAffectation).HasColumnName("id_affectation");
            entity.Property(e => e.AgentId).HasColumnName("agent_id");
            entity.Property(e => e.ContratId).HasColumnName("contrat_id");
            entity.Property(e => e.DateDebut)
                .HasColumnType("date")
                .HasColumnName("date_debut");
            entity.Property(e => e.DateFin)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("date")
                .HasColumnName("date_fin");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.StatutAffectation)
                .HasDefaultValueSql("'''en_attente'''")
                .HasColumnType("enum('active','terminee','suspendue','en_attente','refusee')")
                .HasColumnName("statut_affectation");
        });

        modelBuilder.Entity<Agent>(entity =>
        {
            entity.HasKey(e => e.IdAgent).HasName("PRIMARY");

            entity.ToTable("agent");

            entity.Property(e => e.IdAgent).HasColumnName("id_agent");
            entity.Property(e => e.DateEntree)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("date")
                .HasColumnName("date_entree");
            entity.Property(e => e.Notes)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("notes");
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("telephone");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<AgentCompetence>(entity =>
        {
            entity.HasKey(e => e.IdAgentCompetence).HasName("PRIMARY");

            entity.ToTable("agent_competence");

            entity.Property(e => e.IdAgentCompetence).HasColumnName("id_agent_competence");
            entity.Property(e => e.AgentId).HasColumnName("agent_id");
            entity.Property(e => e.CompetenceId).HasColumnName("competence_id");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.IdClient).HasName("PRIMARY");

            entity.ToTable("client");

            entity.HasIndex(e => e.ContactEmail, "contact_email").IsUnique();

            entity.HasIndex(e => e.Siret, "siret").IsUnique();

            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.ContactEmail).HasColumnName("contact_email");
            entity.Property(e => e.Nom)
                .HasMaxLength(255)
                .HasColumnName("nom");
            entity.Property(e => e.Siret)
                .HasMaxLength(14)
                .IsFixedLength()
                .HasColumnName("siret");
        });

        modelBuilder.Entity<Competence>(entity =>
        {
            entity.HasKey(e => e.IdCompetence).HasName("PRIMARY");

            entity.ToTable("competence");

            entity.HasIndex(e => e.Nom, "nom").IsUnique();

            entity.Property(e => e.IdCompetence).HasColumnName("id_competence");
            entity.Property(e => e.Description)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
        });

        modelBuilder.Entity<Contrat>(entity =>
        {
            entity.HasKey(e => e.IdContrat).HasName("PRIMARY");

            entity.ToTable("contrat");

            entity.Property(e => e.IdContrat).HasColumnName("id_contrat");
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.DateDebut)
                .HasColumnType("date")
                .HasColumnName("date_debut");
            entity.Property(e => e.DateFin)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("date")
                .HasColumnName("date_fin");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.QuotaAgents)
                .HasColumnType("int(11)")
                .HasColumnName("quota_agents");
            entity.Property(e => e.StatutContrat)
                .HasColumnType("enum('en_attente','actif','clos','annule')")
                .HasColumnName("statut_contrat");
            entity.Property(e => e.Titre)
                .HasMaxLength(255)
                .HasColumnName("titre");
        });

        modelBuilder.Entity<Devi>(entity =>
        {
            entity.HasKey(e => e.IdDevis).HasName("PRIMARY");

            entity.ToTable("devis");

            entity.Property(e => e.IdDevis).HasColumnName("id_devis");
            entity.Property(e => e.ContratId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("contrat_id");
            entity.Property(e => e.CreeLe)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("timestamp")
                .HasColumnName("cree_le");
            entity.Property(e => e.MontantHt)
                .HasPrecision(10)
                .HasColumnName("montant_ht");
            entity.Property(e => e.StatutDevis)
                .HasColumnType("enum('en_attente','accepte','refuse')")
                .HasColumnName("statut_devis");
        });

        modelBuilder.Entity<Facture>(entity =>
        {
            entity.HasKey(e => e.IdFacture).HasName("PRIMARY");

            entity.ToTable("facture");

            entity.Property(e => e.IdFacture).HasColumnName("id_facture");
            entity.Property(e => e.ContratId).HasColumnName("contrat_id");
            entity.Property(e => e.DateEcheance)
                .HasColumnType("date")
                .HasColumnName("date_echeance");
            entity.Property(e => e.MontantTtc)
                .HasPrecision(10)
                .HasColumnName("montant_ttc");
            entity.Property(e => e.StatutPaiement)
                .HasColumnType("enum('en_attente','payee','retard')")
                .HasColumnName("statut_paiement");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.IdNotification).HasName("PRIMARY");

            entity.ToTable("notification");

            entity.Property(e => e.IdNotification).HasColumnName("id_notification");
            entity.Property(e => e.CreeLe)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("timestamp")
                .HasColumnName("cree_le");
            entity.Property(e => e.Message)
                .HasColumnType("text")
                .HasColumnName("message");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PRIMARY");

            entity.ToTable("user");

            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(100)
                .HasColumnName("prenom");
            entity.Property(e => e.Pwd)
                .HasMaxLength(60)
                .IsFixedLength()
                .HasColumnName("pwd");
            entity.Property(e => e.URole)
                .HasColumnType("enum('admin','manager','agent')")
                .HasColumnName("u_role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
