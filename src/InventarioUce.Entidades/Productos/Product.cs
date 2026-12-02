using InventarioUce.Entidades.Categorias;
using InventarioUce.Entidades.Pedidos;

namespace InventarioUce.Entidades.Productos;

/// <summary>
/// Producto disponible para la venta y su existencia actual.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
