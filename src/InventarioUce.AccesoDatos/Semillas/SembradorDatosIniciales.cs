using InventarioUce.AccesoDatos.Contexto;
using InventarioUce.Comun.Persistencia;
using InventarioUce.Entidades.Categorias;
using InventarioUce.Entidades.Clientes;
using InventarioUce.Entidades.Productos;
using Microsoft.EntityFrameworkCore;

namespace InventarioUce.AccesoDatos.Semillas;

/// <summary>
/// Carga categorías, productos y clientes de prueba la primera vez que se
/// abre la aplicación. Las comprobaciones evitan duplicar filas.
/// </summary>
public sealed class SembradorDatosIniciales : IInicializadorDatos
{
    private readonly InventarioDbContext _contexto;

    public SembradorDatosIniciales(InventarioDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task InicializarAsync(CancellationToken cancellationToken = default)
    {
        var categorias = await AsegurarCategoriasAsync(cancellationToken);

        if (!await _contexto.Products.AnyAsync(cancellationToken))
        {
            _contexto.Products.AddRange(
                new Product
                {
                    Name = "Laptop básica",
                    Price = 650.00m,
                    Stock = 4,
                    CategoryId = categorias["Computación"]
                },
                new Product
                {
                    Name = "Monitor 24 pulgadas",
                    Price = 189.99m,
                    Stock = 8,
                    CategoryId = categorias["Computación"]
                },
                new Product
                {
                    Name = "Teclado mecánico",
                    Price = 45.90m,
                    Stock = 20,
                    CategoryId = categorias["Periféricos"]
                },
                new Product
                {
                    Name = "Mouse inalámbrico",
                    Price = 25.50m,
                    Stock = 35,
                    CategoryId = categorias["Periféricos"]
                },
                new Product
                {
                    Name = "Router WiFi",
                    Price = 79.99m,
                    Stock = 12,
                    CategoryId = categorias["Redes"]
                },
                new Product
                {
                    Name = "Switch 8 puertos",
                    Price = 55.00m,
                    Stock = 6,
                    CategoryId = categorias["Redes"]
                });

            await _contexto.SaveChangesAsync(cancellationToken);
        }

        if (!await _contexto.Customers.AnyAsync(cancellationToken))
        {
            _contexto.Customers.AddRange(
                new Customer
                {
                    Name = "María López",
                    Document = "1712345678",
                    Email = "maria.lopez@example.com",
                    Phone = "0991111111",
                    Address = "Av. Amazonas 123",
                    IsActive = true
                },
                new Customer
                {
                    Name = "Carlos Pérez",
                    Document = "1798765432",
                    Email = "carlos.perez@example.com",
                    Phone = "0992222222",
                    Address = "Calle Bolívar 456",
                    IsActive = true
                },
                new Customer
                {
                    Name = "Ana Torres",
                    Document = "0102030405",
                    Email = "ana.torres@example.com",
                    Phone = "0993333333",
                    Address = "Av. Sol 789",
                    IsActive = true
                });

            await _contexto.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<Dictionary<string, int>> AsegurarCategoriasAsync(
        CancellationToken cancellationToken)
    {
        var nombresSemilla = new[] { "Computación", "Periféricos", "Redes" };

        var existentes = await _contexto.Categories
            .ToDictionaryAsync(categoria => categoria.Name, categoria => categoria.Id, cancellationToken);

        var faltantes = nombresSemilla
            .Where(nombre => !existentes.ContainsKey(nombre))
            .Select(nombre => new Category { Name = nombre })
            .ToList();

        if (faltantes.Count > 0)
        {
            _contexto.Categories.AddRange(faltantes);
            await _contexto.SaveChangesAsync(cancellationToken);

            foreach (var categoria in faltantes)
            {
                existentes[categoria.Name] = categoria.Id;
            }
        }

        return existentes;
    }
}
