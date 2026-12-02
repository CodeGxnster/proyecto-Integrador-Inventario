namespace InventarioUce.Entidades.Dtos;

public class CategoriaDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int CantidadProductos { get; set; }
}
