using Domain.Categorias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Mappings;

public class CategoriaMapping : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");
        builder.HasKey(k => k.Id);
        builder.Property(e => e.Id).HasColumnName("CategoriaId");
        builder.Property(e => e.Nome).HasMaxLength(60).IsRequired();
    }
}
