using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CeraKurumsal.Models;

public partial class CeraKalipProContext : DbContext
{
    public CeraKalipProContext()
    {
    }

    public CeraKalipProContext(DbContextOptions<CeraKalipProContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Departmanlar> Departmanlars { get; set; }

    public virtual DbSet<IsEmirleri> IsEmirleris { get; set; }

    public virtual DbSet<Personeller> Personellers { get; set; }

    public virtual DbSet<UretimHareketleri> UretimHareketleris { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=CeraKalipPRO;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Departmanlar>(entity =>
        {
            entity.HasKey(e => e.DepartmanId).HasName("PK__Departma__3A23123679311B5D");

            entity.ToTable("Departmanlar");

            entity.Property(e => e.DepartmanId).HasColumnName("DepartmanID");
            entity.Property(e => e.DepartmanAdi).HasMaxLength(50);
            entity.Property(e => e.OlusturulmaTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<IsEmirleri>(entity =>
        {
            entity.HasKey(e => e.IsId).HasName("PK__IsEmirle__927187C082C98463");

            entity.ToTable("IsEmirleri");

            entity.HasIndex(e => e.ProjeKodu, "UQ__IsEmirle__D3A3D0E16D175B26").IsUnique();

            entity.Property(e => e.IsId).HasColumnName("IsID");
            entity.Property(e => e.BaslangicTarihi).HasColumnType("datetime");
            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .HasDefaultValue("Beklemede");
            entity.Property(e => e.IsAdi).HasMaxLength(200);
            entity.Property(e => e.MusteriAdi).HasMaxLength(100);
            entity.Property(e => e.OlusturanPersonelId).HasColumnName("OlusturanPersonelID");
            entity.Property(e => e.Oncelik)
                .HasMaxLength(10)
                .HasDefaultValue("Normal");
            entity.Property(e => e.PlanlananBitisTarihi).HasColumnType("datetime");
            entity.Property(e => e.ProjeKodu).HasMaxLength(20);

            entity.HasOne(d => d.OlusturanPersonel).WithMany(p => p.IsEmirleris)
                .HasForeignKey(d => d.OlusturanPersonelId)
                .HasConstraintName("FK__IsEmirler__Olust__5812160E");
        });

        modelBuilder.Entity<Personeller>(entity =>
        {
            entity.HasKey(e => e.PersonelId).HasName("PK__Personel__0F0C575113BFBCC7");

            entity.ToTable("Personeller");

            entity.HasIndex(e => e.KullaniciAdi, "UQ__Personel__5BAE6A752E395269").IsUnique();

            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.AdSoyad).HasMaxLength(100);
            entity.Property(e => e.AktifMi).HasDefaultValue(true);
            entity.Property(e => e.DepartmanId).HasColumnName("DepartmanID");
            entity.Property(e => e.KullaniciAdi).HasMaxLength(50);
            entity.Property(e => e.Rol).HasMaxLength(20);
            entity.Property(e => e.Sifre).HasMaxLength(50);

            entity.HasOne(d => d.Departman).WithMany(p => p.Personellers)
                .HasForeignKey(d => d.DepartmanId)
                .HasConstraintName("FK__Personell__Depar__5070F446");
        });

        modelBuilder.Entity<UretimHareketleri>(entity =>
        {
            entity.HasKey(e => e.HareketId).HasName("PK__UretimHa__50654B06A4B5F5FA");

            entity.ToTable("UretimHareketleri");

            entity.Property(e => e.HareketId).HasColumnName("HareketID");
            entity.Property(e => e.IsId).HasColumnName("IsID");
            entity.Property(e => e.IslemBaslangic)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IslemBitis).HasColumnType("datetime");
            entity.Property(e => e.Notlar).HasMaxLength(500);
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");

            entity.HasOne(d => d.Is).WithMany(p => p.UretimHareketleris)
                .HasForeignKey(d => d.IsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UretimHare__IsID__5BE2A6F2");

            entity.HasOne(d => d.Personel).WithMany(p => p.UretimHareketleris)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UretimHar__Perso__5CD6CB2B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
