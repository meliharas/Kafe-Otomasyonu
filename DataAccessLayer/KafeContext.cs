using Microsoft.EntityFrameworkCore;
using EntityLayer;
using System;

namespace DataAccessLayer
{
    public class KafeContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=MELIH\SQLEXPRESS;Database=KafeOtomasyonDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Masa> Masalar { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisDetay> SiparisDetaylari { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kategori>().ToTable("Kategori");
            modelBuilder.Entity<Kullanici>().ToTable("Kullanici");
            modelBuilder.Entity<Masa>().ToTable("Masa");
            modelBuilder.Entity<Siparis>().ToTable("Siparis");
            modelBuilder.Entity<SiparisDetay>().ToTable("SiparisDetay");
            modelBuilder.Entity<Urun>().ToTable("Urun");

            modelBuilder.Entity<Kullanici>()
                        .Property(k => k.KullaniciAd)
                        .HasColumnName("KullaniciAdi");
        }
    }
}