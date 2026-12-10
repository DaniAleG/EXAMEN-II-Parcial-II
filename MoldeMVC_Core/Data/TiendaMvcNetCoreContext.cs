using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MoldeMVC_Core.Models;

namespace MoldeMVC_Core.Data;

public partial class TiendaMvcNetCoreContext : DbContext
{
    public TiendaMvcNetCoreContext()
    {
    }

    public TiendaMvcNetCoreContext(DbContextOptions<TiendaMvcNetCoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<PedidosItem> PedidosItems { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Proveedor> Proveedors { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=.;Database=TiendaMVC_NetCore;User Id=sa;Password=123;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.Cedula).HasMaxLength(15);
            entity.Property(e => e.Ciudad).HasMaxLength(50);
            entity.Property(e => e.Direccion).HasMaxLength(100);
            entity.Property(e => e.Foto).HasMaxLength(50);
            entity.Property(e => e.IdIdentity)
                .HasMaxLength(450)
                .HasColumnName("Id_Identity");
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Pais).HasMaxLength(50);
            entity.Property(e => e.Provincia).HasMaxLength(50);
            entity.Property(e => e.Telefono).HasMaxLength(10);
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.FechaPedido).HasColumnType("datetime");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_Pedidos_Clientes");
        });

        modelBuilder.Entity<PedidosItem>(entity =>
        {
            entity.HasKey(e => e.PedidoItemId);

            entity.Property(e => e.PedidoItemId).HasColumnName("PedidoItemID");
            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");

            entity.HasOne(d => d.Pedido).WithMany(p => p.PedidosItems)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidosItems_Pedidos");

            entity.HasOne(d => d.Producto).WithMany(p => p.PedidosItems)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidosItems_Productos");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.CodigoProveedor).HasColumnName("codigo_proveedor");
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.NombreProducto).HasMaxLength(50);
            entity.Property(e => e.Precio).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.CodigoProveedorNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.CodigoProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Productos_Proveedor");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.CodigoProveedor);

            entity.ToTable("Proveedor");

            entity.Property(e => e.CodigoProveedor).HasColumnName("codigo_proveedor");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(32)
                .HasColumnName("ciudad");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.NombreProveedor)
                .HasMaxLength(32)
                .HasColumnName("nombre_proveedor");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
