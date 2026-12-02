using InventarioUce.Entidades.Categorias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventarioUce.AccesoDatos.Configuraciones;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(categoria => categoria.Id);

        builder.Property(categoria => categoria.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(categoria => categoria.Name)
            .IsUnique();
    }
}
