using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PPPKProjekt1.Models;

namespace PPPKProjekt1.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Dokument> Dokuments { get; set; }

    public virtual DbSet<Pacijent> Pacijents { get; set; }

    public virtual DbSet<Povijestbolesti> Povijestbolestis { get; set; }

    public virtual DbSet<Pregled> Pregleds { get; set; }

    public virtual DbSet<Recept> Recepts { get; set; }

    public virtual DbSet<Tippregledum> Tippregleda { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=aws-1-eu-central-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.vzgrbivoslszsykjrqbe;Password=Marko5555!bok;SSL Mode=Require;Trust Server Certificate=true;Timeout=30;CommandTimeout=30;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("auth", "aal_level", new[] { "aal1", "aal2", "aal3" })
            .HasPostgresEnum("auth", "code_challenge_method", new[] { "s256", "plain" })
            .HasPostgresEnum("auth", "factor_status", new[] { "unverified", "verified" })
            .HasPostgresEnum("auth", "factor_type", new[] { "totp", "webauthn", "phone" })
            .HasPostgresEnum("auth", "oauth_registration_type", new[] { "dynamic", "manual" })
            .HasPostgresEnum("auth", "one_time_token_type", new[] { "confirmation_token", "reauthentication_token", "recovery_token", "email_change_token_new", "email_change_token_current", "phone_change_token" })
            .HasPostgresEnum("realtime", "action", new[] { "INSERT", "UPDATE", "DELETE", "TRUNCATE", "ERROR" })
            .HasPostgresEnum("realtime", "equality_op", new[] { "eq", "neq", "lt", "lte", "gt", "gte", "in" })
            .HasPostgresExtension("extensions", "pg_stat_statements")
            .HasPostgresExtension("extensions", "pgcrypto")
            .HasPostgresExtension("extensions", "uuid-ossp")
            .HasPostgresExtension("graphql", "pg_graphql")
            .HasPostgresExtension("vault", "supabase_vault");

        modelBuilder.Entity<Dokument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("dokument_pkey");

            entity.ToTable("dokument");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Datumdodavanja)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("datumdodavanja");
            entity.Property(e => e.Naziv)
                .HasMaxLength(255)
                .HasColumnName("naziv");
            entity.Property(e => e.Pregledid).HasColumnName("pregledid");
            entity.Property(e => e.Putanja)
                .HasMaxLength(255)
                .HasColumnName("putanja");
            entity.Property(e => e.Velicina).HasColumnName("velicina");
            entity.Property(e => e.Vrsta)
                .HasMaxLength(50)
                .HasColumnName("vrsta");

            entity.HasOne(d => d.Pregled).WithMany(p => p.Dokuments)
                .HasForeignKey(d => d.Pregledid)
                .HasConstraintName("dokument_pregledid_fkey");
        });

        modelBuilder.Entity<Pacijent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pacijent_pkey");

            entity.ToTable("pacijent");

            entity.HasIndex(e => e.Oib, "idx_pacijent_oib");

            entity.HasIndex(e => e.Prezime, "idx_pacijent_prezime");

            entity.HasIndex(e => e.Oib, "pacijent_oib_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Datumrodenja).HasColumnName("datumrodenja");
            entity.Property(e => e.Ime)
                .HasMaxLength(100)
                .HasColumnName("ime");
            entity.Property(e => e.Oib)
                .HasMaxLength(11)
                .HasColumnName("oib");
            entity.Property(e => e.Prezime)
                .HasMaxLength(100)
                .HasColumnName("prezime");
            entity.Property(e => e.Spol)
                .HasMaxLength(10)
                .HasColumnName("spol");
        });

        modelBuilder.Entity<Povijestbolesti>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("povijestbolesti_pkey");

            entity.ToTable("povijestbolesti");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Kraj).HasColumnName("kraj");
            entity.Property(e => e.Nazivbolesti)
                .HasMaxLength(200)
                .HasColumnName("nazivbolesti");
            entity.Property(e => e.Pacijentid).HasColumnName("pacijentid");
            entity.Property(e => e.Pocetak).HasColumnName("pocetak");

            entity.HasOne(d => d.Pacijent).WithMany(p => p.Povijestbolestis)
                .HasForeignKey(d => d.Pacijentid)
                .HasConstraintName("povijestbolesti_pacijentid_fkey");
        });

        modelBuilder.Entity<Pregled>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pregled_pkey");

            entity.ToTable("pregled");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Datumvrijeme)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("datumvrijeme");
            entity.Property(e => e.Napomena).HasColumnName("napomena");
            entity.Property(e => e.Pacijentid).HasColumnName("pacijentid");
            entity.Property(e => e.Tippregledaid).HasColumnName("tippregledaid");

            entity.HasOne(d => d.Pacijent).WithMany(p => p.Pregleds)
                .HasForeignKey(d => d.Pacijentid)
                .HasConstraintName("pregled_pacijentid_fkey");

            entity.HasOne(d => d.Tippregleda).WithMany(p => p.Pregleds)
                .HasForeignKey(d => d.Tippregledaid)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("pregled_tippregledaid_fkey");
        });

        modelBuilder.Entity<Recept>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("recept_pkey");

            entity.ToTable("recept");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Datum).HasColumnName("datum");
            entity.Property(e => e.Pacijentid).HasColumnName("pacijentid");
            entity.Property(e => e.Sadrzaj).HasColumnName("sadrzaj");

            entity.HasOne(d => d.Pacijent).WithMany(p => p.Recepts)
                .HasForeignKey(d => d.Pacijentid)
                .HasConstraintName("recept_pacijentid_fkey");
        });

        modelBuilder.Entity<Tippregledum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tippregleda_pkey");

            entity.ToTable("tippregleda");

            entity.HasIndex(e => e.Kod, "tippregleda_kod_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Kod)
                .HasMaxLength(10)
                .HasColumnName("kod");
            entity.Property(e => e.Naziv)
                .HasMaxLength(100)
                .HasColumnName("naziv");
        });
        modelBuilder.HasSequence<int>("seq_schema_version", "graphql").IsCyclic();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
