using InventarioUce.Entidades.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventarioUce.AccesoDatos.Configuraciones;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(usuario => usuario.Id);

        builder.Property(usuario => usuario.Username)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(usuario => usuario.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(usuario => usuario.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(usuario => usuario.Role)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(usuario => usuario.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(usuario => usuario.CreatedAt)
            .IsRequired();

        builder.HasIndex(usuario => usuario.Username)
            .IsUnique();
    }
}
