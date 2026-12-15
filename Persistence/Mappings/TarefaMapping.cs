using Domain.Tarefas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Mappings;

public class TarefaMapping : IEntityTypeConfiguration<Tarefa>
{
  public void Configure(EntityTypeBuilder<Tarefa> builder)
  {
    builder.ToTable("Tarefas");
    builder.HasKey(k => k.Id);
    builder.Property(e => e.Id).HasColumnName("TarefaId");
    builder.Property(e => e.Descricao).HasMaxLength(150).IsRequired();
    builder.Property(e => e.Finalizada).IsRequired();
    builder.Property(e => e.CategoriaId).HasColumnName("CategoriaId").IsRequired();
    builder.HasIndex(e => e.CategoriaId);

    builder
            .HasOne(e => e.Categoria)
            .WithMany(c => c.Tarefas)
            .HasForeignKey(e => e.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
  }
}
