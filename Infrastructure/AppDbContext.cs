using Microsoft.EntityFrameworkCore;
using Lab2a.Domain.Entities;

namespace Lab2a.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) {}

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Producto>()
          .Property(p => p.Precio)
          .HasColumnType("decimal(18,2)");

        mb.Entity<Pedido>()
          .Property(p => p.Total)
          .HasColumnType("decimal(18,2)");

        mb.Entity<Producto>()
          .HasIndex(p => p.Sku)
          .IsUnique();
    }
}