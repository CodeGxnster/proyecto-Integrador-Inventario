using InventarioUce.Entidades.Clientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventarioUce.AccesoDatos.Configuraciones;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(cliente => cliente.Id);

        builder.Property(cliente => cliente.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(cliente => cliente.Document)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(cliente => cliente.Email)
            .HasMaxLength(150);

        builder.Property(cliente => cliente.Phone)
            .HasMaxLength(20);

        builder.Property(cliente => cliente.Address)
            .HasMaxLength(250);

        builder.Property(cliente => cliente.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(cliente => cliente.Document)
            .IsUnique();
    }
}
