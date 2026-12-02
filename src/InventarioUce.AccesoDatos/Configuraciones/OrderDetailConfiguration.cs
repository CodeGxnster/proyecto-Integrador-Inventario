using InventarioUce.Entidades.Pedidos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventarioUce.AccesoDatos.Configuraciones;

public sealed class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>
{
    public void Configure(EntityTypeBuilder<OrderDetail> builder)
    {
        builder.ToTable("OrderDetails");
        builder.HasKey(detalle => detalle.Id);

        builder.Property(detalle => detalle.Quantity)
            .IsRequired();

        builder.Property(detalle => detalle.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(detalle => detalle.Order)
            .WithMany(pedido => pedido.OrderDetails)
            .HasForeignKey(detalle => detalle.OrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(detalle => detalle.Product)
            .WithMany(producto => producto.OrderDetails)
            .HasForeignKey(detalle => detalle.ProductId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(detalle => detalle.OrderId);
        builder.HasIndex(detalle => detalle.ProductId);
    }
}
