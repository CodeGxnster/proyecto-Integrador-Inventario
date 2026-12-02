using InventarioUce.Entidades.Categorias;
using InventarioUce.Entidades.Clientes;
using InventarioUce.Entidades.Pedidos;
using InventarioUce.Entidades.Productos;
using InventarioUce.Entidades.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace InventarioUce.AccesoDatos.Contexto;

/// <summary>
/// Contexto de Entity Framework Core para la base de datos del inventario.
/// </summary>
public class InventarioDbContext : DbContext
{
    public InventarioDbContext(DbContextOptions<InventarioDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventarioDbContext).Assembly);
    }
}
