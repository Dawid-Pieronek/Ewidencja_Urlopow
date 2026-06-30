using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Ewidencja_Urlopow.Models;

public partial class EwidencjaUrlopowDbContext : DbContext
{
    public EwidencjaUrlopowDbContext()
    {
    }

    public EwidencjaUrlopowDbContext(DbContextOptions<EwidencjaUrlopowDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<SlrodzajeUrlopow> SlrodzajeUrlopows { get; set; }

    public virtual DbSet<Slstatusy> Slstatusies { get; set; }

    public virtual DbSet<Tdzialy> Tdzialies { get; set; }

    public virtual DbSet<Tpracownicy> Tpracownicies { get; set; }

    public virtual DbSet<Twnioski> Twnioskis { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EwidencjaUrlopowDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SlrodzajeUrlopow>(entity =>
        {
            entity.HasKey(e => e.RodzajId).HasName("PK__SLRodzaj__19A2F39D1EFE5188");

            entity.ToTable("SLRodzajeUrlopow");

            entity.Property(e => e.RodzajId).HasColumnName("RodzajID");
            entity.Property(e => e.NazwaRodzaju)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Slstatusy>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PK__SLStatus__C8EE204327EAB3D9");

            entity.ToTable("SLStatusy");

            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.NazwaStatusu)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Tdzialy>(entity =>
        {
            entity.HasKey(e => e.DzialId).HasName("PK__TDzialy__33DC2096C6E3A13C");

            entity.ToTable("TDzialy");

            entity.Property(e => e.DzialId).HasColumnName("DzialID");
            entity.Property(e => e.NazwaDzialu)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Tpracownicy>(entity =>
        {
            entity.HasKey(e => e.PracownikId).HasName("PK__TPracown__6848293A769D1B31");

            entity.ToTable("TPracownicy");

            entity.Property(e => e.PracownikId).HasColumnName("PracownikID");
            entity.Property(e => e.DzialId).HasColumnName("DzialID");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Haslo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Imie)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nazwisko)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Dzial).WithMany(p => p.Tpracownicies)
                .HasForeignKey(d => d.DzialId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TPracowni__Dzial__2A4B4B5E");
        });

        modelBuilder.Entity<Twnioski>(entity =>
        {
            entity.HasKey(e => e.WniosekId).HasName("PK__TWnioski__D44A5F0DAFF590EE");

            entity.ToTable("TWnioski");

            entity.Property(e => e.WniosekId).HasColumnName("WniosekID");
            entity.Property(e => e.DataZlozenia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PracownikId).HasColumnName("PracownikID");
            entity.Property(e => e.RodzajId).HasColumnName("RodzajID");
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.ZastepcaId).HasColumnName("ZastepcaID");

            entity.HasOne(d => d.Pracownik).WithMany(p => p.TwnioskiPracowniks)
                .HasForeignKey(d => d.PracownikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TWnioski__Pracow__2D27B809");

            entity.HasOne(d => d.Rodzaj).WithMany(p => p.Twnioskis)
                .HasForeignKey(d => d.RodzajId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TWnioski__Rodzaj__2F10007B");

            entity.HasOne(d => d.Status).WithMany(p => p.Twnioskis)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TWnioski__Status__300424B4");

            entity.HasOne(d => d.Zastepca).WithMany(p => p.TwnioskiZastepcas)
                .HasForeignKey(d => d.ZastepcaId)
                .HasConstraintName("FK__TWnioski__Zastep__2E1BDC42");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
