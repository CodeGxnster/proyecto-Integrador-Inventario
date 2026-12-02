using InventarioUce.Entidades.Pedidos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventarioUce.AccesoDatos.Configuraciones;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(pedido => pedido.Id);

        builder.Property(pedido => pedido.OrderDate)
            .IsRequired();

        builder.Property(pedido => pedido.Total)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(pedido => pedido.Customer)
            .WithMany(cliente => cliente.Orders)
            .HasForeignKey(pedido => pedido.CustomerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pedido => pedido.User)
            .WithMany(usuario => usuario.Orders)
            .HasForeignKey(pedido => pedido.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(pedido => pedido.CustomerId);
        builder.HasIndex(pedido => pedido.UserId);
        builder.HasIndex(pedido => pedido.OrderDate);
    }
}
