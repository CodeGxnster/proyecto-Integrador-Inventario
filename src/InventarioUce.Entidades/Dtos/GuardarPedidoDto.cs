namespace InventarioUce.Entidades.Dtos;

public class GuardarPedidoDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public List<GuardarLineaPedidoDto> Lineas { get; set; } = new();
}
