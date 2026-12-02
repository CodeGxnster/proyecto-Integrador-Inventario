using InventarioUce.Entidades.Productos;

namespace InventarioUce.Entidades.Categorias;

/// <summary>
/// Categoría que agrupa productos del inventario.
/// </summary>
public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
