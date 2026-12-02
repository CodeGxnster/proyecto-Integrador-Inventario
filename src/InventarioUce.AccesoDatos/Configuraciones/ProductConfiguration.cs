using InventarioUce.Entidades.Productos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventarioUce.AccesoDatos.Configuraciones;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(producto => producto.Id);

        builder.Property(producto => producto.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(producto => producto.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(producto => producto.Stock)
            .IsRequired();

        builder.HasOne(producto => producto.Category)
            .WithMany(categoria => categoria.Products)
            .HasForeignKey(producto => producto.CategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(producto => producto.CategoryId);
    }
}
