namespace InventarioUce.Entidades.Dtos;

public class PedidoResumenDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerDocument { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public decimal Total { get; set; }

    public int CantidadLineas { get; set; }
}
