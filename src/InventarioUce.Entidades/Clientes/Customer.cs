using InventarioUce.Entidades.Pedidos;

namespace InventarioUce.Entidades.Clientes;

/// <summary>
/// Cliente que puede registrar pedidos.
/// </summary>
public class Customer
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Document { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
