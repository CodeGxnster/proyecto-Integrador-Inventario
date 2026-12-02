namespace InventarioUce.Entidades.Dtos;

public class FiltroPedidoDto
{
    public int? CustomerId { get; set; }

    public DateTime? FechaDesde { get; set; }

    public DateTime? FechaHasta { get; set; }
}
