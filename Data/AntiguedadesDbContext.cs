using System;
using System.Collections.Generic;
using System.Configuration;
using LaAntanonaAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace LaAntanonaAdmin.Data;

public partial class AntiguedadesDbContext : DbContext
{
    public AntiguedadesDbContext()
    {
    }

    public AntiguedadesDbContext(DbContextOptions<AntiguedadesDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<ImagenesProducto> ImagenesProductos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Promocione> Promociones { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__Categori__A3C02A107BFB20EB");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<ImagenesProducto>(entity =>
        {
            entity.HasKey(e => e.IdImagenProducto).HasName("PK__Imagenes__B5894BD916DC303A");

            entity.ToTable("ImagenesProducto");

            entity.Property(e => e.EsPrincipal).HasDefaultValue(false);
            entity.Property(e => e.NombreArchivo).HasMaxLength(300);

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.ImagenesProductos)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("FK_Imagenes_Productos");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Producto__098892103F8373CE");

            entity.HasIndex(e => e.Slug, "UQ_Productos_Slug").IsUnique();

            entity.Property(e => e.Destacado).HasDefaultValue(false);
            entity.Property(e => e.EsOfertaDelDia).HasDefaultValue(false);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.PrecioNormal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioOferta).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Sku).HasMaxLength(100);
            entity.Property(e => e.Slug).HasMaxLength(200);
            entity.Property(e => e.Vendido).HasDefaultValue(false);

            entity.HasOne(d => d.Categoria).WithMany(p => p.Productos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Productos_Categorias");

            entity.HasOne(d => d.Promocion).WithMany(p => p.Productos)
                .HasForeignKey(d => d.PromocionId)
                .HasConstraintName("FK_Productos_Promociones");
        });

        modelBuilder.Entity<Promocione>(entity =>
        {
            entity.HasKey(e => e.IdPromocion).HasName("PK__Promocio__35F6C2A5DA15557F");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.BannerUrl).HasMaxLength(300);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.LayoutType)
                .HasMaxLength(50)
                .HasDefaultValue("default");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Slug).HasMaxLength(150);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
