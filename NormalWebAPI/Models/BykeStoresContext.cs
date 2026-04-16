using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace NormalWebAPI.Models
{
    public partial class BykeStoresContext : DbContext // Add the partial keyword here
    {
        public BykeStoresContext()
        {

        }

        public BykeStoresContext(DbContextOptions<BykeStoresContext> options)
            : base(options)
        { }

        public virtual DbSet<Brand> Brands { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer("server = DESKTOP - 6B6KT5K; Database = BykeStoreDb; Integrated Security = True; Trusted_Connection = True; TrustServerCertificate = True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Brand>(entity =>
            {
                entity.HasKey(e => e.BrandId).HasName("PK_brands_5E5ABE275BB75DEIA");
                entity.ToTable("brands", "production");
                entity.Property(e => e.BrandId).HasColumnName("brand_id");
                entity.Property(e => e.BrandName)
                      .HasMaxLength(255)
                      .IsUnicode(false)
                      .HasColumnName("brand_name");
            });
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder); // This stays as it is.
    }
}