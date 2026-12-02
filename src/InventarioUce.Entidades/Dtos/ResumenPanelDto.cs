namespace InventarioUce.Entidades.Dtos;

public class ResumenPanelDto
{
    public int TotalProductos { get; set; }

    public int ProductosStockBajo { get; set; }

    public int TotalPedidos { get; set; }

    public decimal VentasDelDia { get; set; }
}
