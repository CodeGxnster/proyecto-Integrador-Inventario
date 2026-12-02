using InventarioUce.Entidades.Clientes;
using InventarioUce.Entidades.Usuarios;

namespace InventarioUce.Entidades.Pedidos;

/// <summary>
/// Cabecera de un pedido realizado por un cliente.
/// </summary>
public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int UserId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    public decimal Total { get; set; }

    public Customer? Customer { get; set; }

    public User? User { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
